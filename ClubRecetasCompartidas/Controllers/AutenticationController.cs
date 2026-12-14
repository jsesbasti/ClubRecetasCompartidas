using System;
using ClubRecetasCompartidas.Dal.Data;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
using ClubRecetasCompartidas.Models.Users;
using ClubRecetasCompartidas.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

// Este Controller servirá para hacer Login y para Registrar (SignUp) a los usuarios de la aplicación.

namespace ClubRecetasCompartidas.Controllers
{
    public class AutenticationController : Controller
    {
        private readonly ClubRecetasCompartidasContext _context;
        private readonly EmailHelper _email;
        private readonly CodigoVerificacionHelper _codigos;

        public AutenticationController(
            ClubRecetasCompartidasContext context,
            EmailHelper email,
            CodigoVerificacionHelper codigos
        )
        {
            _context = context;
            _email = email;
            _codigos = codigos;
        }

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UsuarioViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var usuario = await _context.Usuario.SingleOrDefaultAsync(u =>
                u.NickName == model.NickName
            );
            if (usuario == null)
            {
                ModelState.AddModelError(nameof(model.NickName), "El usuario no existe.");
                return View(model);
            }
            if (
                !PasswordHelper.VerifyPasswordHash(
                    model.Password,
                    usuario.PasswordHash,
                    usuario.PasswordSalt
                )
            )
            {
                ModelState.AddModelError(nameof(model.Password), "Contraseña incorrecta.");
                return View(model);
            }
            HttpContext.Session.SetString("UserName", usuario.NickName);
            HttpContext.Session.SetInt32("TipoUsuario", usuario.FkTipoUsuario);
            // El Layout muestra un aviso mientras el email no esté verificado.
            if (usuario.EmailVerificado)
                HttpContext.Session.Remove("EmailSinVerificar");
            else
                HttpContext.Session.SetString("EmailSinVerificar", "1");
            TempData["SuccessLogin"] = "Inicio de sesión exitoso.";
            return RedirectToAction("Index", "Home");
        }

        //funcion get para crear usuario
        //public ActionResult SignUp()
        //{
        //    return View();
        //}

        [HttpGet]
        public async Task<IActionResult> SignUp()
        {
            await CargarPaisesAsync();
            return View(new SignUpViewModel());
        }

        private async Task CargarPaisesAsync()
        {
            // Países ordenados en el combo
            var paises = await _context.Pais.OrderBy(p => p.Nombre).ToListAsync();
            ViewBag.Paises = new SelectList(paises, "IdPais", "Nombre");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nickName = model.NickName.Trim();
            var email = model.Email.Trim();
            var nombre = model.Nombre.Trim();
            var apellido = model.Apellido.Trim();
            var fechaNacimiento = model.FechaNacimiento;

            if (nombre.Length < 2 || nombre.Length > 50)
                ModelState.AddModelError(
                    nameof(model.Nombre),
                    "El nombre debe tener entre 2 y 50 caracteres."
                );

            if (apellido.Length < 2 || apellido.Length > 50)
                ModelState.AddModelError(
                    nameof(model.Apellido),
                    "El apellido debe tener entre 2 y 50 caracteres."
                );

            if (fechaNacimiento > DateTime.Now)
                ModelState.AddModelError(
                    nameof(model.FechaNacimiento),
                    "La fecha de nacimiento no puede ser mayor a la fecha actual."
                );

            if (nickName.Length < 2 || nickName.Length > 20)
                ModelState.AddModelError(
                    nameof(model.NickName),
                    "El NickName debe tener entre 2 y 20 caracteres."
                );

            if (email.Length > 50)
                ModelState.AddModelError(
                    nameof(model.Email),
                    "El correo no puede superar los 50 caracteres."
                );

            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Usuario.AnyAsync(u => u.NickName == nickName))
            {
                ModelState.AddModelError(nameof(model.NickName), "Ese NickName ya está en uso.");
                return View(model);
            }

            var idpais = model.Pais;
            var pais = await _context.Pais.SingleOrDefaultAsync(p => p.IdPais == idpais);

            if (pais == null)
            {
                ModelState.AddModelError(
                    nameof(model.Pais),
                    "El país indicado no existe en la base de datos."
                );
                return View(model);
            }

            var usuario = new Usuario
            {
                NickName = nickName,
                Email = email,
                FkPais = pais.IdPais,
                Nombre = nombre,
                Apellido = apellido,
                FechaNacimiento = DateOnly.FromDateTime(fechaNacimiento),
                FechaRegistro = DateOnly.FromDateTime(DateTime.Today),
                EmailVerificado = false,
            };

            PasswordHelper.CreatePasswordHash(
                model.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt
            );

            usuario.PasswordHash = passwordHash;
            usuario.PasswordSalt = passwordSalt;

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            // Bienvenida con el código para verificar el email.
            // Si el email falla, el registro sigue siendo válido: el usuario puede pedir otro código desde el aviso.
            var codigo = _codigos.Generar(TipoCodigo.VerificarEmail, usuario.IdUsuario, out _);
            if (codigo != null)
                await _email.EnviarBienvenidaAsync(
                    usuario.Email,
                    usuario.NickName,
                    codigo,
                    CodigoVerificacionHelper.MinutosValidez
                );

            TempData["SuccessRegistro"] = "Usuario creado correctamente.";
            // Sería interesante redirigir al usuario a la página de index

            // return RedirectToAction(nameof(Login));
            HttpContext.Session.SetString("UserName", usuario.NickName);
            HttpContext.Session.SetString("EmailSinVerificar", "1");
            return RedirectToAction("Index", "Home");
        }

        // Función Logout. Cierra sesión y lleva a index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ---------- Recuperación de contraseña ----------

        // Paso 1: el usuario indica su NickName y se le envía un código a su email.
        [HttpGet]
        public IActionResult OlvidePassword()
        {
            return View(new OlvidePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.EnvioCodigos)]
        public async Task<IActionResult> OlvidePassword(OlvidePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nickName = model.NickName.Trim();
            var usuario = await _context.Usuario
                .AsNoTracking()
                .SingleOrDefaultAsync(u => u.NickName == nickName);

            // Solo se envía a emails verificados: si el email tuviera una errata, el código
            // llegaría a un desconocido que podría quedarse con la cuenta.
            // Si se ha superado el límite de envíos, no se envía nada (Generar devuelve null).
            if (usuario != null && usuario.EmailVerificado)
            {
                var codigo = _codigos.Generar(TipoCodigo.RecuperarPassword, usuario.IdUsuario, out _);
                if (codigo != null)
                    await _email.EnviarCodigoRecuperacionAsync(
                        usuario.Email,
                        usuario.NickName,
                        codigo,
                        CodigoVerificacionHelper.MinutosValidez
                    );
            }

            // Mismo mensaje en todos los casos, para no revelar qué cuentas existen.
            TempData["Success"] =
                "Si el usuario existe y su email está verificado, le hemos enviado un código. "
                + "Revisa también la carpeta de spam. Si no llega, espera un minuto antes de pedir otro.";
            return RedirectToAction(nameof(ResetPassword), new { nickName });
        }

        // Paso 2: el usuario escribe el código recibido y su nueva contraseña.
        [HttpGet]
        public IActionResult ResetPassword(string? nickName = null)
        {
            return View(new ResetPasswordViewModel { NickName = nickName });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.IntentosCodigo)]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var nickName = model.NickName.Trim();
            var usuario = await _context.Usuario.SingleOrDefaultAsync(u => u.NickName == nickName);

            if (usuario == null || !_codigos.Validar(TipoCodigo.RecuperarPassword, usuario.IdUsuario, model.Codigo.Trim(), out _))
            {
                ModelState.AddModelError(
                    nameof(model.Codigo),
                    "El código no es válido o ha caducado. Si has fallado varias veces, pide uno nuevo."
                );
                return View(model);
            }

            PasswordHelper.CreatePasswordHash(
                model.NewPassword,
                out byte[] passwordHash,
                out byte[] passwordSalt
            );
            usuario.PasswordHash = passwordHash;
            usuario.PasswordSalt = passwordSalt;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Contraseña cambiada. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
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
