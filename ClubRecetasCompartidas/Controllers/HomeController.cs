using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using ClubRecetasCompartidas.Dal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using ClubRecetasCompartidas.Models;

//Controlador para eventos en la pagina.

namespace ClubRecetasCompartidas.Controllers
{
    public class HomeController : Controller
    {
        private readonly Context _db;
        public HomeController(Context db) => _db = db;
        public async Task<IActionResult> Index()
        {
            try
            {
               // var recetas = await _db.Receta.AsNoTracking().ToListAsync();
                var lista =new List<ListadoViewModel>();
                return View(lista);
            }
            catch
            {
                // Si falla la BD o está vacía/bloqueada, devuelve lista vacía al instante
                var lista = new List<ListadoViewModel>();
                return View(lista);
            }
            ;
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
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
