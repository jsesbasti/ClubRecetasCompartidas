using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using ClubRecetasCompartidas.Dal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using ClubRecetasCompartidas.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;


namespace ClubRecetasCompartidas.Controllers
{
    public class RecetaController : Controller
    {
        private readonly Context _db;
        public RecetaController(Context db) => _db = db;
        public async Task<IActionResult> CambiarFavorito(int id, string returnUrl)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserName")))
            {
                TempData["Error"] = "Debes iniciar sesión para marcar una receta como favorita.";
                return RedirectToAction("Login", "Autentication");
            }
            Usuario? user = null;
            var receta = await _db.Receta.FindAsync(id);
            if (receta != null)
            {
                 user = await _db.Usuario.Where(u => u.NickName == HttpContext.Session.GetString("UserName")).FirstOrDefaultAsync();

                if (user != null)
                {
                    var favor = await _db.UsuarioFavorito
                        .FirstOrDefaultAsync(f => f.FkUsuario == user.IdUsuario && f.FkReceta == receta.IdReceta);
                    if (favor != null)
                    {
                        _db.UsuarioFavorito.Remove(favor);
                    }
                    else
                    {
                        var nuevoFavorito = new UsuarioFavorito
                        {
                            FkUsuario = user.IdUsuario,
                            FkReceta = receta.IdReceta
                        };
                        _db.UsuarioFavorito.Add(nuevoFavorito);
                    }
                    //receta.EsFavorita = !receta.EsFavorita;
                    await _db.SaveChangesAsync();
                }
            }

            // Te devuelve exactamente a la vista/controlador desde donde hiciste clic
            if (!string.IsNullOrEmpty(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> ListadoFavorito()
        {
            //    if (Context.Session.GetString("UserName") != null)
            //    {
            //        ListadoViewModel listadoFavorito = new ListadoViewModel();
            //        //listadoFavorito = await _db.Receta.Where(r => r.EsFavorita).ToListAsync();
            //        //listado de recetas favoritas de usuario logueado ACEPTADAS
            //        return View(listadoFavorito);
            //    }
            //    else {
            //        TempData["sucess"] = "Tienes que loginearte para ver tus favoritos";
            //        return RedirectToAction("Login","Autentication");
            //    }
            return View();
        }

        public async Task<IActionResult> DetalleReceta(int id)

        {
            //conectar a la base de datos y buscar la receta por id Y ACEPTADA
           //esta hecho por encima, REPASAR
            var receta = await _db.Receta
                .Include(r => r.FkUsuarioNavigation)
                .Include(r => r.FkDificultadNavigation)
                .Include(r => r.Foto)
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(r => r.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation)
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation)
                .FirstOrDefaultAsync(r => r.IdReceta == id);

            if (receta == null)
            {
                return NotFound();
            }
            return View(receta);
        }

        public async Task<IActionResult> ModificarReceta(int id)
        {

            //conectar a la base de datos y buscar la receta por id 
            //esta hecho por encima, REPASAR
            var receta = await _db.Receta
    .Include(r => r.FkUsuarioNavigation)
    .Include(r => r.FkDificultadNavigation)
    .Include(r => r.Foto)
    .Include(r => r.RecetaIngrediente)
        .ThenInclude(ri => ri.FkIngredienteNavigation)
    .Include(r => r.RecetaElectrodomestico)
        .ThenInclude(re => re.FkElectrodomesticoNavigation)
    .Include(r => r.RecetaTipoComida)
        .ThenInclude(rt => rt.FkTipoComidaNavigation)
    .FirstOrDefaultAsync(r => r.IdReceta == id);

            if (receta == null)
            {
                return NotFound();
            }
            return View(receta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async  Task<IActionResult> ModificarReceta(Receta receta)
        {
        //si se puede modificar rellenar el tempdata  sucess con ok
        //y si no rellenar el tempdata error con error, si podemos saber el porque,se especifica
             return View(receta);
           
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarReceta(int id)
        {
            var receta = await _db.Receta.FindAsync(id);
            if (receta == null)
            {
                return NotFound();
            }
            _db.Receta.Remove(receta);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Receta eliminada correctamente.";
            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> ResumenReceta()
        { //si el usuario esta logueado y s un creador,
          //mostrarle un resumen de sus recetas, con la posibilidad de modificar o eliminar
          //si es administrador, mostrar resumen de las recetas de todos los usuarios
          //que aun no estan aceptadas, con la posibilidad de modificar o eliminar
            var usuario = await _db.Usuario.FirstOrDefaultAsync(u => u.NickName == HttpContext.Session.GetString("UserName"));
            if (usuario.FkTipoUsuario== 2) 
            {
               
                var resumenRecetas = await _db.Receta
                      .Where(r => r.FkUsuario == usuario.IdUsuario && r.EstaAceptada == false )
                        .Select(r => new ResumenRecetaViewModel
                        {
                            IdReceta = r.IdReceta,
                            Nombre = r.Nombre
                        })
                        .ToListAsync();
                return View(resumenRecetas);

            }
            else if (usuario.FkTipoUsuario == 1)
            {
                var resumenRecetas = await _db.Receta
                      .Where(r => r.EstaAceptada == false)
                        .Select(r => new ResumenRecetaViewModel
                        {
                            IdReceta = r.IdReceta,
                            Nombre = r.Nombre
                        })
                        .ToListAsync();
                return View(resumenRecetas);
            }
            else
            {
                TempData["Error"] = "No tienes permisos para ver este resumen.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: RecetaController
        public ActionResult Index()
        {
            return View();
        }

        // GET: RecetaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RecetaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RecetaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: RecetaController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: RecetaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: RecetaController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: RecetaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
