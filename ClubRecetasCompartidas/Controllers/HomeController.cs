using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using ClubRecetasCompartidas.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

//Controlador para eventos en la pagina.

namespace ClubRecetasCompartidas.Controllers
{
    public class HomeController : Controller
    {
        private readonly Context _db;
        public HomeController(Context db) => _db = db;
        public IActionResult Index()
        {
            return View();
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
