using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;


namespace ClubRecetasCompartidas.Controllers
{
    public class EditorController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<HomeController> _logger;

        public EditorController(Context db, ILogger<HomeController> logger)
        {
            _db = db;
            _logger = logger;
        }
        // GET: EditorController
        public ActionResult EditorDetalleReceta()
        {
            return View();
        }

        //public ActionResult EditorDetalleReceta()
        //{
        //    return View();
        //}


        public async Task<IActionResult> ListadoEditor()
        {
            var recetasPendientes = await _db.Receta
                .AsNoTracking()
                .Where(r => !r.EstaAceptada)
               .Select(r => new ResumenRecetaViewModel
                {
                    IdReceta = r.IdReceta,
                    Nombre = r.Nombre,
                    EstaAceptada = r.EstaAceptada,  
             
                })
                .ToListAsync();
            return View(recetasPendientes);//RedirectToAction("ListadoEditor",recetasPendientes);
        }
        //public async Task<IActionResult> EditorDetalleRecetaAsync(int id)
        public async Task<IActionResult> EditorDetalleReceta(int id)
        {
            var r = await _db.Receta
                .AsNoTracking()
                .Include(x => x.FkDificultadNavigation)
                .Include(x => x.FkUsuarioNavigation)
                .Include(x => x.Foto)
                .Include(x => x.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(x => x.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkUnidadNavigation)
                .Include(x => x.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation)
                .Include(x => x.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation)
                .Include(x => x.UsuarioFavorito)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.IdReceta == id);

            if (r == null)
            {
                return NotFound();
            }

            var viewModel = new DetalleRecetaViewModel
            {
                IdReceta = r.IdReceta,
                Nombre = r.Nombre,
                EstaAceptada = r.EstaAceptada,
                NumeroComensales = r.NumeroComensales,
                TiempoElaboracion = r.TiempoElaboracion,
                FechaCreacion = r.FechaCreacion,
                Elaboracion = r.Elaboracion,
                FkUsuario = r.FkUsuario,
                FkDificultad = r.FkDificultad,
                FkDificultadNavigation = r.FkDificultadNavigation,
                FkUsuarioNavigation = r.FkUsuarioNavigation,
                Foto = r.Foto,
                RecetaElectrodomestico = r.RecetaElectrodomestico,
                RecetaIngrediente = r.RecetaIngrediente,
                RecetaTipoComida = r.RecetaTipoComida,
                UsuarioFavorito = r.UsuarioFavorito
            };


            int? tipoUsuario = null;
            var username = HttpContext.Session.GetString("UserName");

            if (!string.IsNullOrEmpty(username))
            {
               tipoUsuario = await _db.Usuario
                    .Where(u => u.NickName == username)
                    .Select(u => (int?)u.FkTipoUsuario)
                    .FirstOrDefaultAsync();
            }

            ViewBag.TipoUsuario = tipoUsuario;

            return View(viewModel);
        }

        
       [HttpPost]
        public async Task<IActionResult> AceptarRecetaAsync(int id)
        {
            // 1. Seguridad: comprobar que el usuario logueado es Administrador (Tipo 1)
            var username = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized();
            }

            var esAdmin = await _db.Usuario
                .AnyAsync(u => u.NickName == username && u.FkTipoUsuario == 1);

            if (!esAdmin)
            {
                return Forbid();
            }

            // 2. Buscar la receta y marcarla como aceptada
            var receta = await _db.Receta.FindAsync(id);
            if (receta == null)
            {
                return NotFound();
            }

            receta.EstaAceptada = true;
            await _db.SaveChangesAsync();

            // 3. Volver a la vista de detalle (ya sin el botón de aceptar)
            return RedirectToAction("EditorDetalleReceta", new { id = id });
        }
        [HttpGet]
        public async Task<IActionResult> ModificarRecetaEditor(int id)
        {
            var r = await _db.Receta
                .Include(x => x.FkUsuarioNavigation)
                .Include(x => x.Foto)
                .Include(x => x.RecetaIngrediente).ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(x => x.RecetaIngrediente).ThenInclude(ri => ri.FkUnidadNavigation)
                .Include(x => x.RecetaElectrodomestico)
                .Include(x => x.RecetaTipoComida)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.IdReceta == id);

            if (r == null) return NotFound();

            // Seguridad: Si ya está aceptada, no se puede editar
            if (r.EstaAceptada)
            {
                return RedirectToAction("EditorDetalleReceta", new { id = r.IdReceta });
            }

            // Listas para los desplegables y checkboxes de la vista
            ViewBag.Dificultades = new SelectList(await _db.Dificultad.ToListAsync(), "IdDificultad", "Nombre", r.FkDificultad);
            ViewBag.TodosElectrodomesticos = await _db.Electrodomestico.ToListAsync();
            ViewBag.TodosTiposComida = await _db.TipoComida.ToListAsync();

            var viewModel = new DetalleRecetaViewModel
            {
                IdReceta = r.IdReceta,
                Nombre = r.Nombre,
                EstaAceptada = r.EstaAceptada,
                NumeroComensales = r.NumeroComensales,
                TiempoElaboracion = r.TiempoElaboracion,
                FechaCreacion = r.FechaCreacion,
                Elaboracion = r.Elaboracion,
                FkUsuario = r.FkUsuario,
                FkDificultad = r.FkDificultad,
                FkUsuarioNavigation = r.FkUsuarioNavigation,
                Foto = r.Foto,
                RecetaIngrediente = r.RecetaIngrediente,
                RecetaElectrodomestico = r.RecetaElectrodomestico,
                RecetaTipoComida = r.RecetaTipoComida
            };

            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> ModificarRecetaEditor(DetalleRecetaViewModel model)
        {
            var recetaDb = await _db.Receta
                .Include(r => r.Foto)
                .Include(r => r.RecetaIngrediente)
                .Include(r => r.RecetaElectrodomestico)
                .Include(r => r.RecetaTipoComida)
                .FirstOrDefaultAsync(r => r.IdReceta == model.IdReceta);

            if (recetaDb == null) return NotFound();

            // Si se aceptó mientras la editaba, bloqueamos el guardado
            if (recetaDb.EstaAceptada) return Forbid();

            // 1. Actualizar campos básicos
            recetaDb.Nombre = model.Nombre;
            recetaDb.NumeroComensales = model.NumeroComensales;
            recetaDb.TiempoElaboracion = model.TiempoElaboracion;
            recetaDb.FkDificultad = model.FkDificultad;
            recetaDb.Elaboracion = model.Elaboracion;
/*
            // 2. Si subió una foto nueva, la convertimos a byte[] y sustituimos la anterior
            if (nuevaFoto != null && nuevaFoto.Length > 0)
            {
                using var ms = new MemoryStream();
                await nuevaFoto.CopyToAsync(ms);
                var bytesFoto = ms.ToArray();

                var fotoActual = recetaDb.Foto.FirstOrDefault();
                if (fotoActual != null)
                {
                    fotoActual.Imagen = bytesFoto;
                }
                else
                {
                    recetaDb.Foto.Add(new Foto { Imagen = bytesFoto, FkReceta = recetaDb.IdReceta });
                }
            }
*/
            // 3. Actualizar cantidades de ingredientes existentes
            if (model.RecetaIngrediente != null)
            {
                foreach (var ingEditado in model.RecetaIngrediente)
                {
                    var ingDb = recetaDb.RecetaIngrediente
                        .FirstOrDefault(ri => ri.IdRecetaIngrediente == ingEditado.IdRecetaIngrediente);
                    if (ingDb != null)
                    {
                        ingDb.Cantidad = ingEditado.Cantidad;
                    }
                }
            }

            // 4. Actualizar checkboxes de Electrodomésticos
            //recetaDb.RecetaElectrodomestico.Clear();
            //if (electrodomesticosSeleccionados != null)
            //{
            //    foreach (var idElectro in electrodomesticosSeleccionados)
            //    {
            //        recetaDb.RecetaElectrodomestico.Add(new RecetaElectrodomestico
            //        {
            //            FkReceta = recetaDb.IdReceta,
            //            FkElectrodomestico = idElectro
            //        });
            //    }
            //}

            //// 5. Actualizar checkboxes de Tipos de Comida
            //recetaDb.RecetaTipoComida.Clear();
            //if (tiposComidaSeleccionados != null)
            //{
            //    foreach (var idTipo in tiposComidaSeleccionados)
            //    {
            //        recetaDb.RecetaTipoComida.Add(new RecetaTipoComida
            //        {
            //            FkReceta = recetaDb.IdReceta,
            //            FkTipoComida = idTipo
            //        });
            //    }
            //}

            await _db.SaveChangesAsync();

            // Volvemos a la ficha de detalle ya actualizada
            return RedirectToAction("EditorDetalleReceta", new { id = recetaDb.IdReceta });
        }




        // GET: EditorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EditorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: EditorController/Create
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

        // GET: EditorController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: EditorController/Edit/5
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

        // GET: EditorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: EditorController/Delete/5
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
