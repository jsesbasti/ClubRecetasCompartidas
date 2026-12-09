using ClubRecetasCompartidas.Dal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

// Este Controller servirá para hacer Login y para Registrar (SignUp) a los usuarios de la aplicación.


namespace ClubRecetasCompartidas.Controllers
{
    public class AutenticationController : Controller
    {
        // GET: AutenticationController
        public ActionResult Index()
        {
            return View();
        }
        //funcion get para validar usuario

        public IActionResult Login(string? origen = null)
        {
            if (origen == "favoritos")
            {
                TempData["Error"] = "Debes iniciar sesión para ver tus recetas favoritas.";
            }
            return View();
        }
        //funcion get para crear usuario 
       
        public ActionResult SignUp()
        {
            return View();
        }
        // GET: AutenticationController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AutenticationController/Perfil
        //formulario que mueestra  todos los datos del usuario y los puede modificar 
        public ActionResult PerfilUserCreate()
        {
            var usu = new Usuario();
           // buscar por la id del usuario registrado y enviar el usuario entero a la vista
            return View(usu);
        }

        // POST: AutenticationController/Create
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

        // GET: AutenticationController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AutenticationController/Edit/5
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

        // GET: AutenticationController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AutenticationController/Delete/5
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
