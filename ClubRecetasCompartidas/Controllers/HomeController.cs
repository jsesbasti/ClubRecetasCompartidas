using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ClubRecetasCompartidas.Models;

//Controlador para eventos en la pagina.

namespace ClubRecetasCompartidas.Controllers
{
    public class HomeController : Controller
    {
        private readonly Context _db;
        public HomeController(Context db) => _db = db;
        public async Task<IActionResult> Index([FromQuery] FiltrosRecetasViewModel f)
        {
            var recetas = await BuscarRecetaAsync(f);
            return View();
        }

        public async Task<ListadoRecetasViewModel> BuscarRecetas(FiltrosRecetasViewModel f) {

        }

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
