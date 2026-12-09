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
