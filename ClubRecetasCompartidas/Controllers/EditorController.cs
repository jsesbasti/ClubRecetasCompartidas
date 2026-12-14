using System.Globalization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
using ClubRecetasCompartidas.Models.Recetas;
using ClubRecetasCompartidas.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;


namespace ClubRecetasCompartidas.Controllers
{
    public class EditorController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<HomeController> _logger;
        private readonly EmailHelper _email;
        private readonly ModeracionIaHelper _ia;

        public EditorController(Context db, ILogger<HomeController> logger, EmailHelper email, ModeracionIaHelper ia)
        {
            _db = db;
            _logger = logger;
            _email = email;
            _ia = ia;
        }
        //GET: EditorController
        public ActionResult EditorDetalleReceta()
        {
            return View();
        }

        //public ActionResult EditorDetalleReceta()
        //{
        //    return View();
        //}

        private async Task<bool> EsAdministradorAsync()
        {
            var nick = HttpContext.Session.GetString("UserName");

            return !string.IsNullOrEmpty(nick) &&
                await _db.Usuario.AnyAsync(u =>
                    u.NickName == nick &&
                    u.FkTipoUsuario == 1);
        }

        [HttpGet]
        public async Task<IActionResult> ListadoEditor()
        {
            // Comprobar si el usuario es administrador
            if (!await EsAdministradorAsync())
            {
                return StatusCode(403);
            }

            // Obtener las recetas pendientes de publicación (las rechazadas esperan al autor)
            var recetasPendientes = await _db.Receta
                .AsNoTracking()
                .Where(r => r.EstaAceptada == false && r.MotivoRechazo == null)
                .Select(r => new ResumenRecetaViewModel
                {
                    IdReceta = r.IdReceta,
                    Nombre = r.Nombre,
                    EstaAceptada = r.EstaAceptada
                })
                .ToListAsync();

            return View(recetasPendientes);
        }
        //public async Task<IActionResult> EditorDetalleRecetaAsync(int id)
        public async Task<IActionResult> DetalleRecetaEditor(int id)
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
                RecetaDetalle = r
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

            ViewBag.EsAutor = !string.IsNullOrEmpty(username) && await _db.Usuario.AnyAsync(u => u.IdUsuario == r.FkUsuario && u.NickName == username);

            // Solo puede acceder el administrador o el autor
            if (tipoUsuario != 1 && ViewBag.EsAutor != true)
            {
                return NotFound();
            }

            return View(viewModel);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AceptarReceta(int id, bool validar)
        {
            // Comprobar permisos de administrador
            if (!await EsAdministradorAsync())
            {
                return StatusCode(403);
            }

            // Si no se ha marcado la casilla, mantener pendiente
            if (!validar)
            {
                TempData["Validacion"] = "No has publicado la receta.";

                return RedirectToAction(nameof(ListadoEditor));
            }

            // Validar y publicar la receta
            var filas = await _db.Receta
                .Where(r => r.IdReceta == id && !r.EstaAceptada && r.MotivoRechazo == null)
                .ExecuteUpdateAsync(c =>
                    c.SetProperty(r => r.EstaAceptada, true));

            TempData["Validacion"] = filas == 1
                ? "Receta validada y publicada."
                : "La receta ya no estaba pendiente.";

            // Avisar al autor solo si esta petición es la que la ha publicado.
            if (filas == 1)
            {
                var aviso = await _db.Receta
                    .AsNoTracking()
                    .Where(r => r.IdReceta == id)
                    .Select(r => new
                    {
                        r.Nombre,
                        r.FkUsuarioNavigation.Email,
                        r.FkUsuarioNavigation.NickName
                    })
                    .FirstOrDefaultAsync();

                if (aviso != null)
                    await _email.EnviarRecetaAceptadaAsync(aviso.Email, aviso.NickName, aviso.Nombre);
            }

            return RedirectToAction(nameof(ListadoEditor));
        }

        // Opinión orientativa de la IA sobre una receta pendiente. No cambia nada en la base de datos:
        // el administrador decide después con Aceptar o Rechazar.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting(LimitesPeticiones.AnalisisIa)]
        public async Task<IActionResult> AnalizarReceta(int id, CancellationToken ct)
        {
            if (!await EsAdministradorAsync())
            {
                return StatusCode(403);
            }

            if (!_ia.Configurado)
            {
                return StatusCode(503, new { error = "El análisis con IA no está configurado." });
            }

            var receta = await _db.Receta
                .AsNoTracking()
                .Include(r => r.FkDificultadNavigation)
                .Include(r => r.RecetaIngrediente).ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(r => r.RecetaIngrediente).ThenInclude(ri => ri.FkUnidadNavigation)
                .Include(r => r.RecetaElectrodomestico).ThenInclude(re => re.FkElectrodomesticoNavigation)
                .Include(r => r.RecetaTipoComida).ThenInclude(rt => rt.FkTipoComidaNavigation)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.IdReceta == id && !r.EstaAceptada && r.MotivoRechazo == null, ct);
            if (receta == null)
            {
                return NotFound(new { error = "La receta ya no está pendiente." });
            }

            var sugerencia = await _ia.AnalizarAsync(receta, ct);
            if (sugerencia == null)
            {
                return StatusCode(502, new { error = "No se pudo obtener el análisis. Revisa la receta tú mismo." });
            }

            return Json(new
            {
                recomendacion = sugerencia.Recomendacion,
                motivo = sugerencia.Motivo,
                problemas = sugerencia.Problemas,
            });
        }

        private const int MaxMotivoRechazo = ModeracionIaHelper.MaxMotivo; // Tamaño de la columna Receta.MotivoRechazo

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RechazarReceta(int id, string motivo)
        {
            if (!await EsAdministradorAsync())
            {
                return StatusCode(403);
            }

            motivo = motivo?.Trim() ?? "";
            if (motivo.Length == 0 || motivo.Length > MaxMotivoRechazo)
            {
                TempData["RechazoError"] = $"Escribe el motivo del rechazo (máximo {MaxMotivoRechazo} caracteres).";
                return RedirectToAction(nameof(DetalleRecetaEditor), new { id });
            }

            // Solo se rechaza si sigue pendiente: evita pisar la decisión de otro administrador
            var filas = await _db.Receta
                .Where(r => r.IdReceta == id && !r.EstaAceptada && r.MotivoRechazo == null)
                .ExecuteUpdateAsync(c =>
                    c.SetProperty(r => r.MotivoRechazo, motivo));

            TempData["Validacion"] = filas == 1
                ? "Receta rechazada. Se ha avisado al autor."
                : "La receta ya no estaba pendiente.";

            if (filas == 1)
            {
                var aviso = await _db.Receta
                    .AsNoTracking()
                    .Where(r => r.IdReceta == id)
                    .Select(r => new
                    {
                        r.Nombre,
                        r.FkUsuarioNavigation.Email,
                        r.FkUsuarioNavigation.NickName
                    })
                    .FirstOrDefaultAsync();

                if (aviso != null)
                    await _email.EnviarRecetaRechazadaAsync(aviso.Email, aviso.NickName, aviso.Nombre, motivo);
            }

            return RedirectToAction(nameof(ListadoEditor));
        }

        [HttpGet]
        public async Task<IActionResult> ModificarRecetaEditor(int id)
        {
            var nickName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(nickName))
                return RedirectToAction("Login", "Autentication");

            var receta = await BuscarPendientePropiaAsync(id, nickName);
            if (receta == null) return NotFound();

            // Mismo formulario y modelo que Crear receta (Shared/_FormRecetaPartial)
            var model = new CrearRecetaViewModel
            {
                IdReceta = receta.IdReceta,
                Nombre = receta.Nombre,
                NumeroComensales = receta.NumeroComensales,
                TiempoElaboracion = receta.TiempoElaboracion,
                Elaboracion = receta.Elaboracion,
                FkDificultad = receta.FkDificultad,
                Ingredientes = receta.RecetaIngrediente
                    .OrderBy(i => i.IdRecetaIngrediente)
                    .Select(i => new IngredienteViewModel
                    {
                        FkIngrediente = i.FkIngrediente,
                        CantidadIngrediente = i.Cantidad,
                        FkUnidad = i.FkUnidad,
                    })
                    .ToList(),
                Electrodomesticos = receta.RecetaElectrodomestico
                    .Select(e => new ElectrodomesticoViewModel { FkElectrodomestico = e.FkElectrodomestico })
                    .ToList(),
                TiposComida = receta.RecetaTipoComida
                    .Select(t => new TipoComidaViewModel { FkTipoComida = t.FkTipoComida })
                    .ToList(),
            };
            await PrepararFormularioAsync(model, receta);
            return View(model);
        }

        // El id identifica la receta. El autor se comprueba siempre con la sesión.
        private Task<Receta?> BuscarPendientePropiaAsync(int id, string nickName)
        {
            return _db.Receta
                .Include(r => r.FkUsuarioNavigation)
                .Include(r => r.Foto)
                .Include(r => r.RecetaIngrediente)
                .Include(r => r.RecetaElectrodomestico)
                .Include(r => r.RecetaTipoComida)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.IdReceta == id &&
                    !r.EstaAceptada && r.FkUsuarioNavigation.NickName == nickName);
        }

        // Carga lo que el formulario necesita para pintarse: desplegables, nombres de las líneas y datos de solo lectura.
        private async Task PrepararFormularioAsync(CrearRecetaViewModel model, Receta receta)
        {
            await RecetaFormulario.CargarOpcionesAsync(_db, ViewData);
            await RecetaFormulario.CompletarNombresAsync(_db, model);
            model.AutorNombre = receta.FkUsuarioNavigation.Nombre;
            model.FechaCreacion = receta.FechaCreacion;
            model.MotivoRechazo = receta.MotivoRechazo;
            model.FotosActuales = receta.Foto
                .OrderBy(f => f.IdRecetaFoto)
                .Where(f => f.Imagen is { Length: > 0 })
                .Select(f => f.Imagen)
                .ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModificarRecetaEditor(CrearRecetaViewModel model)
        {
            var nickName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(nickName))
                return RedirectToAction("Login", "Autentication");

            if (model.IdReceta <= 0) return BadRequest();

            var receta = await BuscarPendientePropiaAsync(model.IdReceta, nickName);
            if (receta == null) return NotFound();

            // Solo se copian campos editables. Conservamos autor, fecha y estado.
            var nombre = model.Nombre?.Trim() ?? "";
            var elaboracion = model.Elaboracion?.Trim() ?? "";

            await RecetaFormulario.ValidarAsync(_db, model, ModelState);

            var fotos = new List<Foto>();
            if (ModelState.IsValid)
            {
                foreach (var archivo in (model.FotosSubidas ?? []).Where(f => f.Length > 0))
                {
                    try
                    {
                        fotos.Add(await PrepararFotoEdicionAsync(archivo));
                    }
                    catch (Exception ex) when (ex is UnknownImageFormatException ||
                        ex is InvalidImageContentException || ex is NotSupportedException || ex is InvalidDataException)
                    {
                        ModelState.AddModelError("", "No se pudo leer una imagen. Usa JPG, PNG o WebP.");
                        break;
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                if ((model.FotosSubidas ?? []).Any(f => f.Length > 0))
                    ModelState.AddModelError("", "Vuelve a seleccionar las fotos antes de guardar.");
                await PrepararFormularioAsync(model, receta);
                return View(model);
            }

            receta.Nombre = nombre;
            receta.NumeroComensales = (short)model.NumeroComensales;
            receta.TiempoElaboracion = model.TiempoElaboracion;
            receta.FkDificultad = model.FkDificultad.GetValueOrDefault();
            receta.Elaboracion = elaboracion;
            foreach (var foto in fotos)
                receta.Foto.Add(foto);

            // Si estaba rechazada, al corregirla vuelve a la cola de revisión del administrador
            var estabaRechazada = receta.MotivoRechazo != null;
            receta.MotivoRechazo = null;

            ActualizarIngredientes(receta, model.Ingredientes);
            ActualizarSeleccion(
                receta,
                model.Electrodomesticos.Select(e => e.FkElectrodomestico.GetValueOrDefault()).ToHashSet(),
                model.TiposComida.Select(t => t.FkTipoComida.GetValueOrDefault()).ToHashSet());

            // Si la receta se ha publicado durante la edición, se cancela la escritura.
            await using var tx = await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);
            if (!await _db.Receta.AnyAsync(r => r.IdReceta == receta.IdReceta &&
                !r.EstaAceptada && r.FkUsuarioNavigation.NickName == nickName))
                return Conflict("La receta ya no está disponible para editar.");
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["RecetaGuardada"] = estabaRechazada
                ? "Cambios guardados. La receta se ha enviado de nuevo a revisión."
                : "Cambios guardados. La receta sigue pendiente de publicación.";
            return RedirectToAction(nameof(DetalleRecetaEditor), new { id = receta.IdReceta });
        }

        // Los ingredientes no se repiten en una receta (lo valida RecetaFormulario.ValidarAsync):
        // se actualizan las líneas que siguen, se borran las quitadas y se añaden las nuevas.
        private void ActualizarIngredientes(Receta receta, List<IngredienteViewModel> nuevos)
        {
            var pendientes = nuevos.ToDictionary(i => i.FkIngrediente.GetValueOrDefault());

            foreach (var fila in receta.RecetaIngrediente.ToList())
            {
                if (pendientes.Remove(fila.FkIngrediente, out var nuevo))
                {
                    fila.Cantidad = nuevo.CantidadIngrediente.GetValueOrDefault();
                    fila.FkUnidad = nuevo.FkUnidad.GetValueOrDefault();
                }
                else
                {
                    _db.RecetaIngrediente.Remove(fila);
                }
            }

            foreach (var nuevo in pendientes.Values)
                receta.RecetaIngrediente.Add(new RecetaIngrediente
                {
                    FkIngrediente = nuevo.FkIngrediente.GetValueOrDefault(),
                    Cantidad = nuevo.CantidadIngrediente.GetValueOrDefault(),
                    FkUnidad = nuevo.FkUnidad.GetValueOrDefault(),
                });
        }

        private void ActualizarSeleccion(Receta receta, HashSet<int> electro, HashSet<int> tipos)
        {
            // Conservar los enlaces existentes que siguen marcados.
            foreach (var enlace in receta.RecetaElectrodomestico.ToList())
                if (!electro.Remove(enlace.FkElectrodomestico))
                    _db.RecetaElectrodomestico.Remove(enlace);
            foreach (int id in electro)
                receta.RecetaElectrodomestico.Add(new RecetaElectrodomestico { FkElectrodomestico = id });

            foreach (var enlace in receta.RecetaTipoComida.ToList())
                if (!tipos.Remove(enlace.FkTipoComida))
                    _db.RecetaTipoComida.Remove(enlace);
            foreach (int id in tipos)
                receta.RecetaTipoComida.Add(new RecetaTipoComida { FkTipoComida = id });
        }

        private static async Task<Foto> PrepararFotoEdicionAsync(IFormFile archivo)
        {
            using var entrada = archivo.OpenReadStream();
            var opciones = new SixLabors.ImageSharp.Formats.DecoderOptions
            {
                MaxFrames = 1,
                TargetSize = new Size(800, 800)
            };
            using var imagen = await Image.LoadAsync(opciones, entrada);
            var formato = imagen.Metadata.DecodedImageFormat?.Name.ToUpperInvariant();
            if (formato != "JPEG" && formato != "PNG" && formato != "WEBP")
                throw new InvalidDataException();

            imagen.Mutate(x => x.AutoOrient());
            if (imagen.Width > 800 || imagen.Height > 800)
            {
                imagen.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(800, 800), Mode = ResizeMode.Max
                }));
            }
            using var salida = new MemoryStream();
            await imagen.SaveAsJpegAsync(salida, new JpegEncoder { Quality = 75 });
            return new Foto { Nombre = $"{Guid.NewGuid():N}.jpg", Imagen = salida.ToArray() };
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
