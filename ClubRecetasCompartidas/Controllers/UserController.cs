using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models.Users;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;

namespace ClubRecetasCompartidas.Controllers
{
    public class UserController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<UserController> _logger;

        public UserController(Context db, ILogger<UserController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Configuracion()
        {
            var username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(username))
                return (View("Login", "Autentication"));
            var user = await GetUserAsync(username);
            if (user == null)
                return (View("Index", "Home"));

            ConfigViewModel vm = new ConfigViewModel()
            {
                IdUsuario = user.IdUsuario,
                Email = user.Email,
                Username = user.NickName
            };

            return (View());
        }

        public async Task<IActionResult> ChangeUsername(ConfigViewModel user)
        {
            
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
    }
}
