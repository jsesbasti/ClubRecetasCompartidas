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
using Microsoft.EntityFrameworkCore;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;


namespace ClubRecetasCompartidas.Controllers
{
    public class EditorController : Controller
    {
        private readonly Context _db;
        private readonly ILogger<HomeController> _logger;
        private readonly EmailHelper _email;

        public EditorController(Context db, ILogger<HomeController> logger, EmailHelper email)
        {
            _db = db;
            _logger = logger;
            _email = email;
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

        private const int MaxMotivoRechazo = 500; // Tamaño de la columna Receta.MotivoRechazo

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

            await CargarOpcionesEdicionAsync(receta.FkDificultad);
            return View(new DetalleRecetaViewModel { RecetaDetalle = receta });
        }

        // El id identifica la receta. El autor se comprueba siempre con la sesión.
        private Task<Receta?> BuscarPendientePropiaAsync(int id, string nickName)
        {
            return _db.Receta
                .Include(r => r.FkUsuarioNavigation)
                .Include(r => r.Foto)
                .Include(r => r.RecetaIngrediente).ThenInclude(i => i.FkIngredienteNavigation)
                .Include(r => r.RecetaIngrediente).ThenInclude(i => i.FkUnidadNavigation)
                .Include(r => r.RecetaElectrodomestico)
                .Include(r => r.RecetaTipoComida)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.IdReceta == id &&
                    !r.EstaAceptada && r.FkUsuarioNavigation.NickName == nickName);
        }

        private async Task CargarOpcionesEdicionAsync(int dificultad)
        {
            ViewBag.Dificultades = new SelectList(
                await _db.Dificultad.AsNoTracking().ToListAsync(),
                "IdDificultad", "Nombre", dificultad);
            ViewBag.TodosElectrodomesticos = await _db.Electrodomestico.AsNoTracking().ToListAsync();
            ViewBag.TodosTiposComida = await _db.TipoComida.AsNoTracking().ToListAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ModificarRecetaEditor(
            DetalleRecetaViewModel model,
            Dictionary<int, string> cantidades,
            int[] electrodomesticosSeleccionados,
            int[] tiposComidaSeleccionados,
            List<IFormFile> fotosNuevas)
        {
            var nickName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(nickName))
                return RedirectToAction("Login", "Autentication");

            var datos = model.RecetaDetalle;
            if (datos == null || datos.IdReceta <= 0) return BadRequest();

            var receta = await BuscarPendientePropiaAsync(datos.IdReceta, nickName);
            if (receta == null) return NotFound();

            // Solo se copian campos editables. Conservamos autor, fecha y estado.
            var nombre = datos.Nombre?.Trim() ?? "";
            var elaboracion = datos.Elaboracion?.Trim() ?? "";
            if (nombre.Length < 2 || nombre.Length > 200)
                ModelState.AddModelError("", "El nombre debe tener entre 2 y 200 caracteres.");
            if (elaboracion.Length < 10 || elaboracion.Length > 15000)
                ModelState.AddModelError("", "La elaboración debe tener entre 10 y 15000 caracteres.");
            if (datos.NumeroComensales < 1 || datos.TiempoElaboracion < 1)
                ModelState.AddModelError("", "Los comensales y el tiempo deben ser positivos.");
            if (!await _db.Dificultad.AnyAsync(d => d.IdDificultad == datos.FkDificultad))
                ModelState.AddModelError("", "Selecciona una dificultad válida.");

            var tipos = tiposComidaSeleccionados.ToHashSet();
            var electro = electrodomesticosSeleccionados.ToHashSet();
            if (tipos.Count == 0 || !tipos.IsSubsetOf(
                await _db.TipoComida.Select(t => t.IdtipoComida).ToListAsync()))
                ModelState.AddModelError("", "Selecciona al menos un tipo de comida válido.");
            if (!electro.IsSubsetOf(
                await _db.Electrodomestico.Select(e => e.IdElectrodomestico).ToListAsync()))
                ModelState.AddModelError("", "Hay un electrodoméstico que ya no existe.");

            foreach (var fila in receta.RecetaIngrediente)
            {
                if (!cantidades.TryGetValue(fila.IdRecetaIngrediente, out var texto) ||
                    !double.TryParse(texto?.Replace(',', '.'), NumberStyles.Float,
                                     CultureInfo.InvariantCulture, out var cantidad) ||
                    !double.IsFinite(cantidad) || cantidad < 0.01)
                {
                    ModelState.AddModelError("", $"Revisa la cantidad de {fila.FkIngredienteNavigation.Nombre}.");
                    continue;
                }
                fila.Cantidad = cantidad;
            }

            var fotos = new List<Foto>();
            if (ModelState.IsValid)
            {
                foreach (var archivo in fotosNuevas.Where(f => f.Length > 0))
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
                if (fotosNuevas.Count > 0)
                    ModelState.AddModelError("", "Vuelve a seleccionar las fotos antes de guardar.");
                await CargarOpcionesEdicionAsync(datos.FkDificultad);
                ViewBag.SeleccionElectro = electro;
                ViewBag.SeleccionTipos = tipos;
                return View(new DetalleRecetaViewModel { RecetaDetalle = receta });
            }

            receta.Nombre = nombre;
            receta.NumeroComensales = datos.NumeroComensales;
            receta.TiempoElaboracion = datos.TiempoElaboracion;
            receta.FkDificultad = datos.FkDificultad;
            receta.Elaboracion = elaboracion;
            foreach (var foto in fotos)
                receta.Foto.Add(foto);

            // Si estaba rechazada, al corregirla vuelve a la cola de revisión del administrador
            var estabaRechazada = receta.MotivoRechazo != null;
            receta.MotivoRechazo = null;

            ActualizarSeleccion(receta, electro, tipos);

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
