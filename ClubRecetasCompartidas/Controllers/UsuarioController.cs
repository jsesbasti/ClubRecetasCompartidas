using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ClubRecetasCompartidas.Dal.Models;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;
using ClubRecetasCompartidas.Tools;
using ClubRecetasCompartidas.Models.Users.ConfigModels;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ClubRecetasCompartidas.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<UsuarioController> _logger;
        private readonly EmailHelper _email;

        public UsuarioController(Context db, ILogger<UsuarioController> logger, EmailHelper email)
        {
            _db = db;
            _logger = logger;
            _email = email;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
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

            var emailAnterior = user.Email;
            user.Email = emailConf.Email;
            _db.Usuario.Update(user);
            await _db.SaveChangesAsync();

            if (!string.Equals(emailAnterior, user.Email, StringComparison.OrdinalIgnoreCase))
                await _email.EnviarCambioEmailAsync(emailAnterior, user.Email, user.NickName);
            TempData["SuccessEmail"] = "Email cambiado correctamente";
            return RedirectToAction("Configuracion");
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

            return PartialView("_MenuUsuarioPartial");  
        }


    }
}
