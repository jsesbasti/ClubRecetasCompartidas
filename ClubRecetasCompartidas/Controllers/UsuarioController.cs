using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

using ClubRecetasCompartidas.Dal.Models;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using ClubRecetasCompartidas.Tools;
using ClubRecetasCompartidas.Models.Users;
using ClubRecetasCompartidas.Models.Users.ConfigModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ClubRecetasCompartidas.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<UsuarioController> _logger;
        private readonly EmailHelper _email;
        private readonly CodigoVerificacionHelper _codigos;

        public UsuarioController(
            Context db,
            ILogger<UsuarioController> logger,
            EmailHelper email,
            CodigoVerificacionHelper codigos)
        {
            _db = db;
            _logger = logger;
            _email = email;
            _codigos = codigos;
        }

        [HttpGet]
        public async Task<IActionResult> Configuracion()
        {
            var username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(username))
                return (RedirectToAction("Login", "Autentication"));
            var user = await GetUserAsync(username);
            if (user == null)
                return (RedirectToAction("Index", "Home"));

            return (View(BuildConfig(user)));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeUsername(int idUsuario,
            [Bind(Prefix = nameof(ConfigViewModel.UserConf))] UserConfigViewModel userConf)
        {
            var user = await GetUserAsync(idUsuario);
            if (user == null)
                return RedirectToAction("Logout", "Autentication");

            if (!ModelState.IsValid)
                return View("Configuracion", BuildConfig(user));

            if (!PasswordHelper.VerifyPasswordHash(userConf.Password, user.PasswordHash, user.PasswordSalt))
            {
                ModelState.AddModelError($"{nameof(ConfigViewModel.UserConf)}.{nameof(UserConfigViewModel.Password)}", "Password incorrecta");
                return View("Configuracion", BuildConfig(user));
            }

            user.NickName = userConf.Username;
            _db.Usuario.Update(user);
            await _db.SaveChangesAsync();
            HttpContext.Session.SetString("UserName", user.NickName);
            TempData["SuccessUser"] = "Usuario cambiado correctamente";
            return RedirectToAction("Configuracion");
        }

        // El email no cambia aquí: se envía un código a la dirección nueva y el cambio
        // se aplica en ConfirmarCambioEmail cuando el usuario lo introduce.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.EnvioCodigos)]
        public async Task<IActionResult> ChangeEmail(int idUsuario,
            [Bind(Prefix = nameof(ConfigViewModel.EmailConf))] EmailConfViewModel emailConf)
        {
            var user = await GetUserAsync(idUsuario);
            if (user == null)
                return RedirectToAction("Logout", "Autentication");

            if (!ModelState.IsValid)
                return View("Configuracion", BuildConfig(user));

            if (!PasswordHelper.VerifyPasswordHash(emailConf.Password, user.PasswordHash, user.PasswordSalt))
            {
                ModelState.AddModelError($"{nameof(ConfigViewModel.EmailConf)}.{nameof(EmailConfViewModel.Password)}", "Password incorrecta");
                return View("Configuracion", BuildConfig(user));
            }

            var emailNuevo = emailConf.Email.Trim();
            if (string.Equals(emailNuevo, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                TempData["SuccessEmail"] = "Ese ya es tu email actual.";
                return RedirectToAction("Configuracion");
            }

            var campoEmail = $"{nameof(ConfigViewModel.EmailConf)}.{nameof(EmailConfViewModel.Email)}";
            var codigo = _codigos.Generar(TipoCodigo.CambiarEmail, user.IdUsuario, out var espera, emailNuevo);
            if (codigo == null)
            {
                ModelState.AddModelError(campoEmail, CodigoVerificacionHelper.MensajeEspera(espera));
                return View("Configuracion", BuildConfig(user));
            }

            var enviado = await _email.EnviarCodigoVerificacionAsync(
                emailNuevo, user.NickName, codigo, CodigoVerificacionHelper.MinutosValidez, esCambioDeEmail: true);
            if (!enviado)
            {
                ModelState.AddModelError(campoEmail, "No se ha podido enviar el email. Comprueba la dirección o inténtalo más tarde.");
                return View("Configuracion", BuildConfig(user));
            }

            TempData["EmailPendiente"] = emailNuevo;
            return RedirectToAction(nameof(ConfirmarCambioEmail));
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmarCambioEmail()
        {
            var user = await GetUsuarioSesionAsync();
            if (user == null)
                return RedirectToAction("Login", "Autentication");

            ViewBag.EsCambioDeEmail = true;
            ViewBag.EmailDestino = TempData["EmailPendiente"] as string ?? "tu nueva dirección";
            return View("VerificarEmail", new VerificarCodigoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.IntentosCodigo)]
        public async Task<IActionResult> ConfirmarCambioEmail(VerificarCodigoViewModel model)
        {
            var user = await GetUsuarioSesionAsync();
            if (user == null)
                return RedirectToAction("Login", "Autentication");

            // El email nuevo se guardó junto al código: no se usa nada del formulario salvo el código.
            if (!ModelState.IsValid
                || !_codigos.Validar(TipoCodigo.CambiarEmail, user.IdUsuario, model.Codigo.Trim(), out var emailNuevo)
                || string.IsNullOrEmpty(emailNuevo))
            {
                if (ModelState.IsValid)
                    ModelState.AddModelError(nameof(model.Codigo),
                        "El código no es válido o ha caducado. Si has fallado varias veces, vuelve a pedir el cambio.");
                ViewBag.EsCambioDeEmail = true;
                ViewBag.EmailDestino = "tu nueva dirección";
                return View("VerificarEmail", model);
            }

            var emailAnterior = user.Email;
            user.Email = emailNuevo;
            user.EmailVerificado = true; // se ha demostrado que la dirección nueva es suya
            await _db.SaveChangesAsync();
            HttpContext.Session.Remove("EmailSinVerificar");

            await _email.EnviarCambioEmailAsync(emailAnterior, emailNuevo, user.NickName);

            TempData["SuccessEmail"] = "Email cambiado y verificado correctamente.";
            return RedirectToAction("Configuracion");
        }

        // ---------- Verificación del email ----------

        [HttpGet]
        public async Task<IActionResult> VerificarEmail()
        {
            var user = await GetUsuarioSesionAsync();
            if (user == null)
                return RedirectToAction("Login", "Autentication");

            if (user.EmailVerificado)
            {
                HttpContext.Session.Remove("EmailSinVerificar");
                TempData["SuccessEmail"] = "Tu email ya está verificado.";
                return RedirectToAction("Configuracion");
            }

            ViewBag.EsCambioDeEmail = false;
            ViewBag.EmailDestino = user.Email;
            return View(new VerificarCodigoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.IntentosCodigo)]
        public async Task<IActionResult> VerificarEmail(VerificarCodigoViewModel model)
        {
            var user = await GetUsuarioSesionAsync();
            if (user == null)
                return RedirectToAction("Login", "Autentication");

            if (!ModelState.IsValid
                || !_codigos.Validar(TipoCodigo.VerificarEmail, user.IdUsuario, model.Codigo.Trim(), out _))
            {
                if (ModelState.IsValid)
                    ModelState.AddModelError(nameof(model.Codigo),
                        "El código no es válido o ha caducado. Si has fallado varias veces, pide uno nuevo.");
                ViewBag.EsCambioDeEmail = false;
                ViewBag.EmailDestino = user.Email;
                return View(model);
            }

            user.EmailVerificado = true;
            await _db.SaveChangesAsync();
            HttpContext.Session.Remove("EmailSinVerificar");

            TempData["SuccessEmail"] = "Email verificado correctamente.";
            return RedirectToAction("Configuracion");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.EnvioCodigos)]
        public async Task<IActionResult> ReenviarVerificacion()
        {
            var user = await GetUsuarioSesionAsync();
            if (user == null)
                return RedirectToAction("Login", "Autentication");

            if (user.EmailVerificado)
                return RedirectToAction(nameof(VerificarEmail));

            var codigo = _codigos.Generar(TipoCodigo.VerificarEmail, user.IdUsuario, out var espera);
            if (codigo == null)
                TempData["ErrorVerificacion"] = CodigoVerificacionHelper.MensajeEspera(espera);
            else if (await _email.EnviarCodigoVerificacionAsync(
                         user.Email, user.NickName, codigo, CodigoVerificacionHelper.MinutosValidez, esCambioDeEmail: false))
                TempData["SuccessVerificacion"] = "Te hemos enviado un código nuevo.";
            else
                TempData["ErrorVerificacion"] = "No se ha podido enviar el email. Inténtalo más tarde.";

            return RedirectToAction(nameof(VerificarEmail));
        }

        // Usuario de la sesión actual (no se fía de ningún id que venga del formulario).
        private async Task<Usuario?> GetUsuarioSesionAsync()
        {
            var username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(username))
                return null;
            return await _db.Usuario.FirstOrDefaultAsync(u => u.NickName == username);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePasswd(int idUsuario,
            [Bind(Prefix = nameof(ConfigViewModel.PasswdConf))] PasswordConfViewModel passwdConf)
        {
            var user = await GetUserAsync(idUsuario);
            if (user == null)
                return RedirectToAction("Logout", "Autentication");

            if (!ModelState.IsValid)
                return View("Configuracion", BuildConfig(user));

            if (!PasswordHelper.VerifyPasswordHash(passwdConf.Password, user.PasswordHash, user.PasswordSalt))
            {
                ModelState.AddModelError($"{nameof(ConfigViewModel.PasswdConf)}.{nameof(PasswordConfViewModel.Password)}", "Password incorrecta");
                return View("Configuracion", BuildConfig(user));
            }

            PasswordHelper.CreatePasswordHash(passwdConf.NewPassword, out byte[] PasswordHash, out byte[] PasswordSalt);
            user.PasswordHash = PasswordHash;
            user.PasswordSalt = PasswordSalt;
            _db.Usuario.Update(user);
            await _db.SaveChangesAsync();
            TempData["SuccessPass"] = "Password cambiada correctamente";
            return RedirectToAction("Configuracion");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount(int idUsuario,
            [Bind(Prefix = nameof(ConfigViewModel.DeleteConf))] DeleteAccountViewModel deleteConf)
        {
            var user = await GetUserAsync(idUsuario);
            if (user == null || user.NickName != HttpContext.Session.GetString("UserName"))
                return RedirectToAction("Logout", "Autentication");

            if (!ModelState.IsValid)
                return View("Configuracion", BuildConfig(user));

            if (!PasswordHelper.VerifyPasswordHash(deleteConf.Password, user.PasswordHash, user.PasswordSalt))
            {
                ModelState.AddModelError($"{nameof(ConfigViewModel.DeleteConf)}.{nameof(DeleteAccountViewModel.Password)}", "Password incorrecta");
                return View("Configuracion", BuildConfig(user));
            }

            await using var transaction = await _db.Database.BeginTransactionAsync();
            // Los favoritos que otros usuarios tienen sobre sus recetas no tienen cascade hacia Receta
            await _db.UsuarioFavorito
                .Where(f => _db.Receta.Any(r => r.IdReceta == f.FkReceta && r.FkUsuario == user.IdUsuario))
                .ExecuteDeleteAsync();
            _db.Usuario.Remove(user);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            HttpContext.Session.Clear();
            TempData["Success"] = "Tu cuenta ha sido eliminada.";
            return RedirectToAction("Index", "Home");
        }

        private static ConfigViewModel BuildConfig(Usuario user)
        {
            return new ConfigViewModel()
            {
                IdUsuario = user.IdUsuario,
                DeleteConf = new(),
                PasswdConf = new(),
                EmailConf = new() { Email = user.Email },
                UserConf = new() { Username = user.NickName }
            };
        }

        private async Task<Usuario?>  GetUserAsync(string username)
        {
            var query = _db.Usuario.AsQueryable();
            query = query.Where(u => u.NickName == username);

            var user = await query.FirstOrDefaultAsync();
            if (user == null)
                TempData["error"] = "No existe el usuario";
            return (user);
        }

        private async Task<Usuario?> GetUserAsync(int id)
        {
            var query = _db.Usuario.AsQueryable();
            query = query.Where(u => u.IdUsuario == id);

            var user = await query.FirstOrDefaultAsync();
            if (user == null)
                TempData["error"] = "No existe el usuario";
            return (user);
        }

        // 1. Nueva función privada que recibe el NickName y devuelve solo el texto del tipo
        private async Task<string> GetTipoUsuarioAsync(string username)
        {
            var tipo = await _db.Usuario
                .Where(u => u.NickName == username)
                .Select(u => u.FkTipoUsuarioNavigation.Nombre) // Trae directo el texto de la otra tabla
                .FirstOrDefaultAsync();

            return tipo ?? "Usuario"; // Si no encuentra nada, devuelve "Usuario" por defecto
        }

        // 2. Tu método del desplegable usando esa nueva función
        [HttpGet]
        public async Task<IActionResult> ObtenerDesplegable()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return PartialView("_MenuUsuarioPartial"); // No hay sesión iniciada
            }

            ViewBag.UserName = userName;
            ViewBag.TipoUsuario = await GetTipoUsuarioAsync(userName);
            // Se lee de la BD y no de la sesión: así funciona aunque la sesión sea anterior al login actual
            ViewBag.IdTipoUsuario = await _db.Usuario
                .Where(u => u.NickName == userName)
                .Select(u => (int?)u.FkTipoUsuario)
                .FirstOrDefaultAsync();

            return PartialView("_MenuUsuarioPartial");  
        }


    }
}
