using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using ClubRecetasCompartidas.Dal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using ClubRecetasCompartidas.Models;


namespace ClubRecetasCompartidas.Controllers
{
    public class RecetaController : Controller
    {
        private readonly Context _db;
        public RecetaController(Context db) => _db = db;
        public async Task<IActionResult> CambiarFavorito(int id, string returnUrl)
        {
            var receta = await _db.Receta.FindAsync(id);
            if (receta != null)
            {
                //receta.EsFavorita = !receta.EsFavorita;
                await _db.SaveChangesAsync();
            }

            // Te devuelve exactamente a la vista/controlador desde donde hiciste clic
            if (!string.IsNullOrEmpty(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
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
