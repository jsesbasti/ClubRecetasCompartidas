using System;
using System.Diagnostics;
using ClubRecetasCompartidas.Dal.Data;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
//using ClubRecetasCompartidas.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

//using Microsoft.EntityFrameworkCore.Metadata.Internal;
//using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;

namespace ClubRecetasCompartidas.Controllers
{
    public class RecetaController : Controller
    {
        // private readonly Context _db;
        private readonly ClubRecetasCompartidasContext _db;

        public RecetaController(ClubRecetasCompartidasContext db)
        {
            _db = db;
        }

        // public RecetaController(Context db) => _db = db;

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

        public async Task<IActionResult> ListadoFavorito()
        {
            //    if (Context.Session.GetString("UserName") != null)
            //    {
            //        ListadoViewModel listadoFavorito = new ListadoViewModel();
            //        //listadoFavorito = await _db.Receta.Where(r => r.EsFavorita).ToListAsync();
            //        //listado de recetas favoritas de usuario logueado ACEPTADAS
            //        return View(listadoFavorito);
            //    }
            //    else {
            //        TempData["sucess"] = "Tienes que loginearte para ver tus favoritos";
            //        return RedirectToAction("Login","Autentication");
            //    }
            return View();
        }

        public async Task<IActionResult> DetalleReceta(int id)
        {
            //conectar a la base de datos y buscar la receta por id Y ACEPTADA
            //esta hecho por encima, REPASAR
            var receta = await _db
                .Receta.Include(r => r.FkUsuarioNavigation)
                .Include(r => r.FkDificultadNavigation)
                .Include(r => r.Foto)
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(r => r.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation)
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation)
                .FirstOrDefaultAsync(r => r.IdReceta == id);

            if (receta == null)
            {
                return NotFound();
            }
            return View(receta);
        }

        public async Task<IActionResult> ModificarReceta(int id)
        {
            //conectar a la base de datos y buscar la receta por id
            //esta hecho por encima, REPASAR
            var receta = await _db
                .Receta.Include(r => r.FkUsuarioNavigation)
                .Include(r => r.FkDificultadNavigation)
                .Include(r => r.Foto)
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(r => r.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation)
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation)
                .FirstOrDefaultAsync(r => r.IdReceta == id);

            if (receta == null)
            {
                return NotFound();
            }
            return View(receta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ModificarReceta(Receta receta)
        {
            //si se puede modificar rellenar el tempdata  sucess con ok
            //y si no rellenar el tempdata error con error, si podemos saber el porque,se especifica
            return View(receta);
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

        //// GET: RecetaController/CrearReceta
        //public ActionResult CrearReceta()
        //{
        //    return View();
        //}

        [HttpGet]
        public async Task<IActionResult> CrearReceta()
        {
            await CargarDificultadesAsync();
            await CargarTiposComidaAsync();
            await CargarElectrodomesticosAsync();
            await CargarOpcionesIngredienteAsync();
            return View(new CrearRecetaViewModel());
        }

        private async Task CargarTiposComidaAsync()
        {
            var tiposComida = await _db.TipoComida.OrderBy(t => t.Nombre).ToListAsync();

            ViewBag.TiposComida = new SelectList(
                tiposComida,
                nameof(TipoComida.IdtipoComida),
                nameof(TipoComida.Nombre)
            );
        }

        private async Task CargarElectrodomesticosAsync()
        {
            var electrodomesticos = await _db.Electrodomestico.OrderBy(e => e.Nombre).ToListAsync();

            ViewBag.Electrodomesticos = new SelectList(
                electrodomesticos,
                nameof(Electrodomestico.IdElectrodomestico),
                nameof(Electrodomestico.Nombre)
            );
        }

        private async Task CargarOpcionesIngredienteAsync()
        {
            var ingredientes = await _db.Ingrediente.OrderBy(i => i.Nombre).ToListAsync();

            var unidades = await _db.Unidad.OrderBy(u => u.Nombre).ToListAsync();

            ViewBag.Ingredientes = new SelectList(
                ingredientes,
                nameof(Ingrediente.IdIngrediente),
                nameof(Ingrediente.Nombre)
            );

            ViewBag.Unidades = new SelectList(
                unidades,
                nameof(Unidad.IdUnidad),
                nameof(Unidad.Nombre)
            );
        }

        private async Task CargarDificultadesAsync()
        {
            // Dificultades ordenadas en el combo de fácil a difícil, por el IdDificultad (1, 2, 3)
            var dificultades = await _db.Dificultad.OrderBy(d => d.IdDificultad).ToListAsync();
            ViewBag.Dificultades = new SelectList(dificultades, "IdDificultad", "Nombre");
        }

        // POST: RecetaController/CrearReceta constructor con validaciones y guardado en la base de datos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearReceta(CrearRecetaViewModel model)
        {
            var nickName = HttpContext.Session.GetString("Usuario");

            if (string.IsNullOrEmpty(nickName))
            {
                return RedirectToAction("Login", "Authentication");
            }

            var usuario = await _db.Usuario.SingleOrDefaultAsync(u => u.NickName == nickName);

            if (usuario is null)
            {
                HttpContext.Session.Remove("Usuario");
                return RedirectToAction("Login", "Authentication");
            }

            var nombre = model.Nombre?.Trim() ?? "";
            var elaboracion = model.Elaboracion?.Trim() ?? "";
            var idDificultad = model.FkDificultad.GetValueOrDefault();

            if (nombre.Length < 2 || nombre.Length > 200)
            {
                ModelState.AddModelError(
                    nameof(model.Nombre),
                    "El nombre debe tener entre 2 y 200 caracteres."
                );
            }

            if (model.NumeroComensales < 1 || model.NumeroComensales > 10)
            {
                ModelState.AddModelError(
                    nameof(model.NumeroComensales),
                    "Los comensales deben ser entre 1 y 10."
                );
            }

            if (model.TiempoElaboracion < 1 || model.TiempoElaboracion > 200)
            {
                ModelState.AddModelError(
                    nameof(model.TiempoElaboracion),
                    "El tiempo de elaboración debe estar entre 1 y 200 minutos."
                );
            }

            if (elaboracion.Length < 10 || elaboracion.Length > 500)
            {
                ModelState.AddModelError(
                    nameof(model.Elaboracion),
                    "La descripción debe tener entre 10 y 500 caracteres."
                );
            }

            if (
                idDificultad <= 0
                || !await _db.Dificultad.AnyAsync(d => d.IdDificultad == idDificultad)
            )
            {
                ModelState.AddModelError(
                    nameof(model.FkDificultad),
                    "Selecciona una dificultad válida."
                );
            }

            var idTipoComida = model.FkTipoComida.GetValueOrDefault();
            if (
                idTipoComida <= 0
                || !await _db.TipoComida.AnyAsync(t => t.IdtipoComida == idTipoComida)
            )
            {
                ModelState.AddModelError(
                    nameof(model.FkTipoComida),
                    "Selecciona un tipo de comida válido."
                );
            }

            var idElectrodomestico = model.FkElectrodomestico.GetValueOrDefault();
            if (
                idElectrodomestico <= 0
                || !await _db.Electrodomestico.AnyAsync(e =>
                    e.IdElectrodomestico == idElectrodomestico
                )
            )
            {
                ModelState.AddModelError(
                    nameof(model.FkElectrodomestico),
                    "Selecciona un electrodoméstico válido."
                );
            }

            if (!ModelState.IsValid)
            {
                await CargarDificultadesAsync();
                await CargarTiposComidaAsync();
                await CargarElectrodomesticosAsync();
                return View(model);
            }

            var receta = new Receta
            {
                Nombre = nombre,
                EstaAceptada = false,
                NumeroComensales = (short)model.NumeroComensales,
                TiempoElaboracion = model.TiempoElaboracion,
                FechaCreacion = DateOnly.FromDateTime(DateTime.Today),
                Elaboracion = elaboracion,
                FkUsuario = usuario.IdUsuario,
                FkDificultad = idDificultad,
            };

            receta.RecetaTipoComida.Add(new RecetaTipoComida { FkTipoComida = idTipoComida });

            receta.RecetaElectrodomestico.Add(
                new RecetaElectrodomestico { FkElectrodomestico = idElectrodomestico }
            );

            var idIngrediente = model.FkIngrediente.GetValueOrDefault();
            var cantidad = model.CantidadIngrediente.GetValueOrDefault();
            var idUnidad = model.FkUnidad.GetValueOrDefault();

            if (
                idIngrediente <= 0
                || !await _db.Ingrediente.AnyAsync(i => i.IdIngrediente == idIngrediente)
            )
            {
                ModelState.AddModelError(
                    nameof(model.FkIngrediente),
                    "Selecciona un ingrediente válido."
                );
            }

            if (!double.IsFinite(cantidad) || cantidad <= 0)
            {
                ModelState.AddModelError(
                    nameof(model.CantidadIngrediente),
                    "Introduce una cantidad mayor que cero."
                );
            }

            if (idUnidad <= 0 || !await _db.Unidad.AnyAsync(u => u.IdUnidad == idUnidad))
            {
                ModelState.AddModelError(nameof(model.FkUnidad), "Selecciona una unidad válida.");
            }

            receta.RecetaIngrediente.Add(
                new RecetaIngrediente
                {
                    FkIngrediente = idIngrediente,
                    Cantidad = cantidad,
                    FkUnidad = idUnidad,
                }
            );

            _db.Receta.Add(receta);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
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
