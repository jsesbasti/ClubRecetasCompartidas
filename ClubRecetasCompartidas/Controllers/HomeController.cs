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
        public async Task<IActionResult> BuscarRecetas(string q)
        {
            var query = _db.Receta
                .AsNoTracking()
                .Where(r => r.EstaAceptada);

            // Si hay texto escrito, filtramos por nombre de receta O por ingrediente
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(r => r.Nombre.Contains(q) ||
                                         r.RecetaIngrediente.Any(ri => ri.FkIngredienteNavigation.Nombre.Contains(q)));
            }

           
            var resultados = await query
                .Select(r => new ListadoViewModel
                {
                    IdReceta = r.IdReceta,
                    Nombre = r.Nombre,
                    TiempoElaboracion = r.TiempoElaboracion,
                    NombreDificultad = r.FkDificultadNavigation.Nombre,
                    Foto = r.Foto.ToList(),
                    // Si gestionas favoritos por usuario logueado, aquí va tu lógica actual para EsFavorita
                    EsFavorita = false
                })
                .ToListAsync();

            return PartialView("_GridRecetasPartial", resultados);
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
