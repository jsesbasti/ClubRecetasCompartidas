using ClubRecetasCompartidas.Dal.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ClubRecetasCompartidas.Dal.Data;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Este Controller servirá para hacer Login y para Registrar (SignUp) a los usuarios de la aplicación.


namespace ClubRecetasCompartidas.Controllers
{
    public class AutenticationController : Controller
    {
        private readonly ClubRecetasCompartidasContext _context;
        public AutenticationController(ClubRecetasCompartidasContext context)
        {
            _context = context;
        }

        // GET: AutenticationController
        public ActionResult Index()
        {
            return View();
        }
        //funcion get para validar usuario
        public ActionResult Login()
        {
            return View();
        }
        //funcion get para crear usuario 
        public ActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nickName = model.NickName.Trim();
            var email = model.Email.Trim();

            if (nickName.Length < 2 || nickName.Length > 20)
                ModelState.AddModelError(nameof(model.NickName),
                    "El NickName debe tener entre 2 y 20 caracteres.");

            if (email.Length > 50)
                ModelState.AddModelError(nameof(model.Email),
                    "El correo no puede superar los 50 caracteres.");

            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Usuario.AnyAsync(u => u.NickName == nickName))
            {
                ModelState.AddModelError(nameof(model.NickName),
                    "Ese NickName ya está en uso.");
                return View(model);
            }

            var nombrePais = model.Pais.Trim();
            var pais = await _context.Pais
                .SingleOrDefaultAsync(p => p.Nombre == nombrePais);

            if (pais == null)
            {
                ModelState.AddModelError(nameof(model.Pais),
                    "El país indicado no existe en la base de datos.");
                return View(model);
            }

            var usuario = new Usuario
            {
                NickName = nickName,
                Email = email,
                FkPais = pais.IdPais
            };

            usuario.Password = new PasswordHasher<Usuario>()
                .HashPassword(usuario, model.Password);

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Usuario creado correctamente.";
            return RedirectToAction(nameof(SignUp));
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
