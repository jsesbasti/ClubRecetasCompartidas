using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;

using System.Diagnostics;
using ClubRecetasCompartidas.Models.Recetas;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Context = ClubRecetasCompartidas.Dal.Data.ClubRecetasCompartidasContext;

namespace ClubRecetasCompartidas.Controllers
{
    public class RecetaController : Controller
    {
        // private readonly Context _db;
        private readonly Context _db;

        public RecetaController(Context db)
        {
            _db = db;
        }

        // public RecetaController(Context db) => _db = db;

        public async Task<IActionResult> CambiarFavorito(int id, string returnUrl)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserName")))
            {
                TempData["Error"] = "Debes iniciar sesión para marcar una receta como favorita.";
                return RedirectToAction("Login", "Autentication");
            }
            Usuario? user = null;
            var receta = await _db.Receta.FindAsync(id);
            if (receta != null)
            {
                 user = await _db.Usuario.Where(u => u.NickName == HttpContext.Session.GetString("UserName")).FirstOrDefaultAsync();

                if (user != null)
                {
                    var favor = await _db.UsuarioFavorito
                        .FirstOrDefaultAsync(f => f.FkUsuario == user.IdUsuario && f.FkReceta == receta.IdReceta);
                    if (favor != null)
                    {
                        _db.UsuarioFavorito.Remove(favor);
                    }
                    else
                    {
                        var nuevoFavorito = new UsuarioFavorito
                        {
                            FkUsuario = user.IdUsuario,
                            FkReceta = receta.IdReceta
                        };
                        _db.UsuarioFavorito.Add(nuevoFavorito);
                    }
                    //receta.EsFavorita = !receta.EsFavorita;
                    await _db.SaveChangesAsync();
                }
            }

            // Te devuelve exactamente a la vista/controlador desde donde hiciste clic
            if (!string.IsNullOrEmpty(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> ListadoFavorito()
        {
            var username = HttpContext.Session.GetString("UserName");
            if (username != null)
            {
                var user = await _db.Usuario.Where(u => u.NickName == username).FirstOrDefaultAsync();

                if (user == null)
                {
                    // La sesión apunta a un usuario que ya no existe: se cierra y se pide login.
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "Autentication", new { origen = "favoritos" });
                }
                ListadoViewModel listadoFavorito = new ListadoViewModel();
                var favor = await _db.UsuarioFavorito
                    .Where(f => f.FkUsuario == user.IdUsuario)
                    .Select(f => f.FkReceta)
                    .ToListAsync();

                var resultados = new List<TarjetaRecetaViewModel>();

                if (favor.Any())
                {
                    resultados = await _db.Receta
                        .Where(r => favor.Contains(r.IdReceta))?
                        .Select(r => new TarjetaRecetaViewModel
                        {
                            IdReceta = r.IdReceta,
                            Nombre = r.Nombre,
                            TiempoElaboracion = r.TiempoElaboracion,
                            NombreDificultad = r.FkDificultadNavigation.Nombre,
                            FotoPrincipal = r.Foto.FirstOrDefault().Imagen,
                            EsFavorita = true
                        })
                        .ToListAsync();
                }


                listadoFavorito.listaTarjetas = resultados;
                //listado de recetas favoritas de usuario logueado ACEPTADAS
                return View(listadoFavorito);
            }
            else
            {
                TempData["sucess"] = "Tienes que hacer login para ver tus favoritos";
                return RedirectToAction("Login", "Autentication");
            }
        }

        public async Task<IActionResult> DetalleReceta(int id)
        {
            //conectar a la base de datos y buscar la receta por id 
            
            var receta = await BuscarRecetaAsync(id);

            if (receta == null)
            {
                return NotFound();
            }
            DetalleRecetaViewModel re = new DetalleRecetaViewModel() { 
                RecetaDetalle = receta
            };
            return View(re);
        }

        public async Task<IActionResult> ModificarReceta(int id)
        {
            //conectar a la base de datos y buscar la receta por id
            //esta hecho por encima, REPASAR
            var receta = await BuscarRecetaAsync(id);

            if (receta == null)
            {
                return NotFound();
            }
            return View(receta);
        }

        private async Task<Receta?> BuscarRecetaAsync(int id)
        {
            var query = _db.Receta.AsQueryable();

            query = query.Include(r => r.FkUsuarioNavigation);
            query = query.Include(r => r.FkDificultadNavigation);
            query = query.Include(r => r.Foto);
            query = query
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation);
            query = query
                .Include(r => r.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation);
            query = query
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation);
            var receta = await query.FirstOrDefaultAsync(r => r.IdReceta == id);
            return (receta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async  Task<IActionResult> ModificarReceta(Receta receta)
        {
            //si se puede modificar rellenar el tempdata  sucess con ok
            //y si no rellenar el tempdata error con error, si podemos saber el porque,se especifica
            return View(receta);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarReceta(int id)
        {
            var receta = await _db.Receta.FindAsync(id);
            if (receta == null)
            {
                return NotFound();
            }
            _db.Receta.Remove(receta);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Receta eliminada correctamente.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> MisRecetas(bool publicadas = true)
        {
            // Obtener el nombre del usuario conectado
            var nickName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(nickName))
            {
                return RedirectToAction("Login", "Autentication");
            }

            // Buscar al usuario en la base de datos
            var usuario = await _db.Usuario
                .FirstOrDefaultAsync(u => u.NickName == nickName);

            if (usuario == null)
            {
                return RedirectToAction("Login", "Autentication");
            }

            // Obtener exclusivamente sus recetas
            var recetas = await _db.Receta
                .AsNoTracking()
                //.Where(r => r.FkUsuario == usuario.IdUsuario
                //         && r.EstaAceptada == true)
                .Where(r => r.FkUsuario == usuario.IdUsuario
                        && r.EstaAceptada == publicadas)
                .OrderBy(r => r.Nombre)
                .Select(r => new ResumenRecetaViewModel
                {
                    IdReceta = r.IdReceta,
                    Nombre = r.Nombre,
                    EstaAceptada = r.EstaAceptada,
                    MotivoRechazo = r.MotivoRechazo
                })
                .ToListAsync();

            ViewBag.Publicadas = publicadas;

            return View(recetas);
        }

        public async Task<IActionResult> ResumenReceta()
        { //si el usuario esta logueado y s un creador,
          //mostrarle un resumen de sus recetas, con la posibilidad de modificar o eliminar
          //si es administrador, mostrar resumen de las recetas de todos los usuarios
          //que aun no estan aceptadas, con la posibilidad de modificar o eliminar
            var usuario = await _db.Usuario.FirstOrDefaultAsync(u => u.NickName == HttpContext.Session.GetString("UserName"));
            if (usuario.FkTipoUsuario== 2) 
            {
               
                var resumenRecetas = await _db.Receta
                      .Where(r => r.FkUsuario == usuario.IdUsuario && r.EstaAceptada == false )
                        .Select(r => new ResumenRecetaViewModel
                        {
                            IdReceta = r.IdReceta,
                            Nombre = r.Nombre
                        })
                        .ToListAsync();
                return View(resumenRecetas);

            }
            else if (usuario.FkTipoUsuario == 1)
            {
                var resumenRecetas = await _db.Receta
                      .Where(r => r.EstaAceptada == false && r.MotivoRechazo == null)
                        .Select(r => new ResumenRecetaViewModel
                        {
                            IdReceta = r.IdReceta,
                            Nombre = r.Nombre
                        })
                        .ToListAsync();
                return View(resumenRecetas);
            }
            else
            {
                TempData["Error"] = "No tienes permisos para ver este resumen.";
                return RedirectToAction("Index", "Home");
            }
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

        [HttpGet]
        public async Task<IActionResult> CrearReceta()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserName")))
            {
                return RedirectToAction("Login", "Autentication");
            }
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

        // Rellena los nombres que la vista muestra en las líneas de las listas al repintar el formulario
        private async Task CompletarNombresAsync(CrearRecetaViewModel model)
        {
            var nombresIngredientes = await _db.Ingrediente.ToDictionaryAsync(
                i => i.IdIngrediente,
                i => i.Nombre
            );
            var nombresUnidades = await _db.Unidad.ToDictionaryAsync(
                u => u.IdUnidad,
                u => u.Nombre
            );
            var nombresTiposComida = await _db.TipoComida.ToDictionaryAsync(
                t => t.IdtipoComida,
                t => t.Nombre
            );
            var nombresElectrodomesticos = await _db.Electrodomestico.ToDictionaryAsync(
                e => e.IdElectrodomestico,
                e => e.Nombre
            );

            foreach (var ingrediente in model.Ingredientes)
            {
                ingrediente.NombreIngrediente = nombresIngredientes.GetValueOrDefault(
                    ingrediente.FkIngrediente.GetValueOrDefault()
                ) ?? "";
                ingrediente.NombreUnidad = nombresUnidades.GetValueOrDefault(
                    ingrediente.FkUnidad.GetValueOrDefault()
                ) ?? "";
            }

            foreach (var tipoComida in model.TiposComida)
                tipoComida.NombreTipoComida = nombresTiposComida.GetValueOrDefault(
                    tipoComida.FkTipoComida.GetValueOrDefault()
                ) ?? "";

            foreach (var electrodomestico in model.Electrodomesticos)
                electrodomestico.NombreElectrodomestico =
                    nombresElectrodomesticos.GetValueOrDefault(
                        electrodomestico.FkElectrodomestico.GetValueOrDefault()
                    ) ?? "";
        }

        // Comprueba que los ids de las listas existen y no se repiten; los errores van al ModelState
        private async Task ValidarListasRecetaAsync(CrearRecetaViewModel model)
        {
            var idsIngredientes = (
                await _db.Ingrediente.Select(i => i.IdIngrediente).ToListAsync()
            ).ToHashSet();
            var idsUnidades = (await _db.Unidad.Select(u => u.IdUnidad).ToListAsync()).ToHashSet();
            var idsTiposComida = (
                await _db.TipoComida.Select(t => t.IdtipoComida).ToListAsync()
            ).ToHashSet();
            var idsElectrodomesticos = (
                await _db.Electrodomestico.Select(e => e.IdElectrodomestico).ToListAsync()
            ).ToHashSet();

            for (var i = 0; i < model.Ingredientes.Count; i++)
            {
                var ingrediente = model.Ingredientes[i];

                if (!idsIngredientes.Contains(ingrediente.FkIngrediente.GetValueOrDefault()))
                    ModelState.AddModelError(
                        $"Ingredientes[{i}].FkIngrediente",
                        "Selecciona un ingrediente válido."
                    );

                if (!idsUnidades.Contains(ingrediente.FkUnidad.GetValueOrDefault()))
                    ModelState.AddModelError(
                        $"Ingredientes[{i}].FkUnidad",
                        "Selecciona una unidad válida."
                    );
            }

            for (var i = 0; i < model.TiposComida.Count; i++)
            {
                if (!idsTiposComida.Contains(model.TiposComida[i].FkTipoComida.GetValueOrDefault()))
                    ModelState.AddModelError(
                        $"TiposComida[{i}].FkTipoComida",
                        "Selecciona un tipo de comida válido."
                    );
            }

            for (var i = 0; i < model.Electrodomesticos.Count; i++)
            {
                if (
                    !idsElectrodomesticos.Contains(
                        model.Electrodomesticos[i].FkElectrodomestico.GetValueOrDefault()
                    )
                )
                    ModelState.AddModelError(
                        $"Electrodomesticos[{i}].FkElectrodomestico",
                        "Selecciona un electrodoméstico válido."
                    );
            }

            if (model.Ingredientes.GroupBy(i => i.FkIngrediente).Any(g => g.Count() > 1))
                ModelState.AddModelError(nameof(model.Ingredientes), "Hay ingredientes repetidos.");

            if (model.TiposComida.GroupBy(t => t.FkTipoComida).Any(g => g.Count() > 1))
                ModelState.AddModelError(
                    nameof(model.TiposComida),
                    "Hay tipos de comida repetidos."
                );

            if (model.Electrodomesticos.GroupBy(e => e.FkElectrodomestico).Any(g => g.Count() > 1))
                ModelState.AddModelError(
                    nameof(model.Electrodomesticos),
                    "Hay electrodomésticos repetidos."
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
            var nickName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(nickName))
            {
                return RedirectToAction("Login", "Autentication");
            }

            var usuario = await _db.Usuario.SingleOrDefaultAsync(u => u.NickName == nickName);

            if (usuario is null)
            {
                HttpContext.Session.Remove("UserName");
                return RedirectToAction("Login", "Authentication");
            }

            var nombre = model.Nombre?.Trim() ?? "";
            var elaboracion = model.Elaboracion?.Trim() ?? "";
            var idDificultad = model.FkDificultad.GetValueOrDefault();

            await ValidarListasRecetaAsync(model);

            if (!ModelState.IsValid)
            {
                await CargarDificultadesAsync();
                await CargarTiposComidaAsync();
                await CargarElectrodomesticosAsync();
                await CargarOpcionesIngredienteAsync();
                await CompletarNombresAsync(model);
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

            foreach (var tipoComida in model.TiposComida)
            {
                receta.RecetaTipoComida.Add(
                    new RecetaTipoComida
                    {
                        FkTipoComida = tipoComida.FkTipoComida.GetValueOrDefault(),
                    }
                );
            }

            foreach (var electrodomestico in model.Electrodomesticos)
            {
                receta.RecetaElectrodomestico.Add(
                    new RecetaElectrodomestico
                    {
                        FkElectrodomestico =
                            electrodomestico.FkElectrodomestico.GetValueOrDefault(),
                    }
                );
            }

            foreach (var ingrediente in model.Ingredientes)
            {
                receta.RecetaIngrediente.Add(
                    new RecetaIngrediente
                    {
                        FkIngrediente = ingrediente.FkIngrediente.GetValueOrDefault(),
                        Cantidad = ingrediente.CantidadIngrediente.GetValueOrDefault(),
                        FkUnidad = ingrediente.FkUnidad.GetValueOrDefault(),
                    }
                );
            }
            //@*---------------------------------------------------------------------------------------------------------------*@

            if (model.FotosSubidas != null && model.FotosSubidas.Count > 0)
            {
                foreach (var archivo in model.FotosSubidas)
                {
                    if (archivo.Length > 0)
                    {
                        var bytesReducidos = await ProcesarYReducirFotoAsync(archivo);

                        receta.Foto.Add(new Foto
                        {
                            Nombre = Path.GetFileName(archivo.FileName),
                            Imagen = bytesReducidos
                        });
                    }
                }
            }

            //@*---------------------------------------------------------------------------------------------------------------*@
            _db.Receta.Add(receta);
            await _db.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        //@*---------------------------------------------------------------------------------------------------------------*@
        private async Task<byte[]> ProcesarYReducirFotoAsync(IFormFile archivo)
        {
            using var streamEntrada = archivo.OpenReadStream();
            using var imagen = await Image.LoadAsync(streamEntrada);

            if (imagen.Width > 800 || imagen.Height > 800)
            {
                imagen.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(800, 800),
                    Mode = ResizeMode.Max
                }));
            }

            using var streamSalida = new MemoryStream();
            await imagen.SaveAsJpegAsync(streamSalida, new JpegEncoder { Quality = 75 });

            return streamSalida.ToArray();
        }

        //@*---------------------------------------------------------------------------------------------------------------*@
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
