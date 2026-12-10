using System.Diagnostics;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;

//Controlador para eventos en la pagina.

namespace ClubRecetasCompartidas.Controllers
{
    public class HomeController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<HomeController> _logger;

        public HomeController(Context db, ILogger<HomeController> logger)
        {
            _db = db;
            _logger = logger;
        }

        //public async Task<IActionResult> Index()
        //{
        //    // 1. Si hay usuario logueado, sacamos los IDs de sus recetas favoritas en una sola consulta
        //    HashSet<int> idsFavoritas = new HashSet<int>();
        //    var username = HttpContext.Session.GetString("UserName");

        //    if (!string.IsNullOrEmpty(username))
        //    {
        //        var idUsuario = await _db.Usuario
        //            .Where(u => u.NickName == username)
        //            .Select(u => (int?)u.IdUsuario)
        //            .FirstOrDefaultAsync();

        //        if (idUsuario != null)
        //        {
        //            var favs = await _db.UsuarioFavorito
        //                .Where(uf => uf.FkUsuario == idUsuario)
        //                .Select(uf => uf.FkReceta)
        //                .ToListAsync();

        //            idsFavoritas = new HashSet<int>(favs);
        //        }
        //    }

        //    // 2. Traemos todas las recetas aceptadas y marcamos cuáles tienen el corazón rojo
        //    var recetas = await _db.Receta
        //        .AsNoTracking()
        //        .Where(r => r.EstaAceptada)
        //        .Select(r => new TarjetaRecetaViewModel
        //        {
        //            IdReceta = r.IdReceta,
        //            Nombre = r.Nombre,
        //            TiempoElaboracion = r.TiempoElaboracion,
        //            NombreDificultad = r.FkDificultadNavigation.Nombre,
        //            FotoPrincipal = r.Foto.FirstOrDefault().Imagen,
        //            EsFavorita = idsFavoritas.Contains(r.IdReceta)
        //        })
        //        .ToListAsync(); 
        //    return View(recetas);
        //}

       
public async Task<IActionResult> Index([FromQuery] FiltrosRecetasViewModel f)
        {
            var username = HttpContext.Session.GetString("UserName");
            Usuario? user = null;
            try
            {
                if (!string.IsNullOrEmpty(username))
                    user = await _db
                        .Usuario.Where(u => u.NickName == username)
                        .FirstOrDefaultAsync();
                ListadoViewModel lVm = await BuscarRecetaAsync(f, user);
                return View(lVm);
            }
            catch (Exception ex)
            {
                // Si falla la BD o está vacía/bloqueada, devuelve un listado vacío al instante
                _logger.LogError(ex, "Error al cargar el listado de recetas");
                return View(new ListadoViewModel());
            }
        }

        public async Task<ListadoViewModel> BuscarRecetaAsync(
            FiltrosRecetasViewModel f,
            Usuario? user
        )
        {
            var query = _db.Receta.AsQueryable();
            query = query.Include(r => r.FkUsuarioNavigation);
            query = query.Include(r => r.FkDificultadNavigation);
            query = query.Include(r => r.Foto);
            query = query
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation);
            query = query
                .Include(r => r.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation);
            query = query
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation);
            var recetas = await query.AsSplitQuery().ToListAsync();
            ListadoViewModel listado = new ListadoViewModel();
            foreach (Receta r in recetas)
            {
                var tarjeta = TarjetaRecetaViewModel.FromReceta(r);

                if (user != null)
                    tarjeta.EsFavorita =
                        await _db
                            .UsuarioFavorito.Where(f =>
                                f.FkUsuario == user.IdUsuario && f.FkReceta == r.IdReceta
                            )
                            .FirstOrDefaultAsync() != null
                            ? true
                            : false;

                foreach (var item in r.RecetaTipoComida)
                    tarjeta.ListTipoComida.Add(item.FkTipoComidaNavigation.Nombre);
                listado.listaTarjetas.Add(tarjeta);
            }
            return listado;
        }


        


        [HttpGet]
        // Endpoint para buscar recetas por nombre o ingrediente, devuelve un PartialView con los resultados
        [HttpGet]
        [ActionName("BuscarRecetasAsync")]
        public async Task<IActionResult> BuscarRecetasAsync(string q)
        {
                
            // 1. Obtener el ID del usuario logueado (si hay sesión activa)
            int? idUsuario = null;
            var username = HttpContext.Session.GetString("UserName");
            if (!string.IsNullOrEmpty(username))
            {
                idUsuario = await _db.Usuario
                    .Where(u => u.NickName == username)
                    .Select(u => (int?)u.IdUsuario)
                    .FirstOrDefaultAsync();
            }

            // 2. Partir solo de las recetas aceptadas
            var query = _db.Receta
                .AsNoTracking()
                .Where(r => r.EstaAceptada);

            // 3. Buscar en los 5 sitios a la vez si hay texto escrito
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(r =>
                    r.Nombre.Contains(q) ||
                    r.FkDificultadNavigation.Nombre.Contains(q) ||
                    r.RecetaIngrediente.Any(ri => ri.FkIngredienteNavigation.Nombre.Contains(q)) ||
                    r.RecetaElectrodomestico.Any(re => re.FkElectrodomesticoNavigation.Nombre.Contains(q)) ||
                    r.RecetaTipoComida.Any(rt => rt.FkTipoComidaNavigation.Nombre.Contains(q))
                );
            }

            // 4. Traer los IDs de recetas favoritas del usuario en UNA sola consulta rápida
            HashSet<int> idsFavoritas = new HashSet<int>();
            if (idUsuario != null)
            {
                var favs = await _db.UsuarioFavorito
                    .Where(uf => uf.FkUsuario == idUsuario)
                    .Select(uf => uf.FkReceta)
                    .ToListAsync();
                idsFavoritas = new HashSet<int>(favs);
            }

            // 5. Proyectar solo los datos que necesita la tarjeta (sin cargar entidades enteras)
            var resultados = await query
                .Select(r => new TarjetaRecetaViewModel
                {
                    IdReceta = r.IdReceta,
                    Nombre = r.Nombre,
                    TiempoElaboracion = r.TiempoElaboracion,
                    NombreDificultad = r.FkDificultadNavigation.Nombre,
                    FotoPrincipal = r.Foto.FirstOrDefault().Imagen,
                    EsFavorita = idsFavoritas.Contains(r.IdReceta)
                })
                .ToListAsync();
            ListadoViewModel listado = new ListadoViewModel();
            listado.listaTarjetas = resultados;
            return PartialView("_GridRecetasPartial", listado);
        }


            [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                }
            );
        }
    }
}
