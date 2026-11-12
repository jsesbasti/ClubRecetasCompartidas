using System.Globalization;
using DAL.DTOs;
using DAL.Exceptions;
using DAL.Services;
using DAL.Models;
using System.Diagnostics;

namespace DAL;

static class Program
{
    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("1 Opciones Usuarios | 2 Opciones Recetas | 3 Opciones Electrodomesticos");
            Console.WriteLine("4 Opciones Tipos de comida | 5 Opciones Ingredientes | 6 Opciones Unidades");
            Console.WriteLine("0 Salir");

            Console.WriteLine("Z Opciones FOTO");

            Console.Write("Opción: ");
            string? opcion = Console.ReadLine()?.Trim();

            

            if (opcion is null or "0") break; // null = fin de la entrada (Ctrl+D / Ctrl+Z)
            try
            {
                switch (opcion)
                {
                    case "1": await OpcionesUsuario(); break;
                    case "2": await OpcionesReceta(); break;
                    case "3": await OpcionesElectrodomestico(); break;
                    case "4": await OpcionesTipoComida(); break;
                    case "5": await OpcionesIngrediente(); break;
                    case "6": await OpcionesUnidad(); break;
                    case "Z": await OpcionesFoto(); break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            catch (ValorDuplicadoException e)
            {
                Console.WriteLine(e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error.");
                Debug.WriteLine(e.InnerException is null ? e.Message : $"{e.Message} ({e.InnerException.Message})");
            }
        }
    }

    static async Task OpcionesUsuario()
    {
        Console.WriteLine("1 Crear Usuario | 2 Listar Usuarios | 3 Buscar Usuario");
        Console.WriteLine("4 Borrar Usuario | 5 Modificar Usuario | 6 Añadir Favorito");
        Console.WriteLine("7 Quitar Favorito | 8 Listar Favoritos | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearUsuarioAsync(); break;
            case "2": await ListarUsuariosAsync(); break;
            case "3": await BuscarUsuarioAsync(); break;
            case "4": await BorrarUsuarioAsync(); break;
            case "5": await ModificarUsuarioAsync(); break;
            case "6": await CrearFavoritoAsync(); break;
            case "7": await BorrarFavoritoAsync(); break;
            case "8": await ListarFavoritosAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static async Task OpcionesReceta()
    {
        Console.WriteLine("1 Crear Receta | 2 Listar Recetas | 3 Buscar Receta");
        Console.WriteLine("4 Borrar Receta | 5 Modificar Receta | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearRecetaAsync(); break;
            case "2": await ListarRecetasAsync(); break;
            case "3": await BuscarRecetaAsync(); break;
            case "4": await BorrarRecetaAsync(); break;
            case "5": await ModificaRecetaAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static async Task OpcionesElectrodomestico()
    {
        Console.WriteLine("1 Crear Electrodomestico | 2 Listar Electrodomesticos | 3 Buscar Electrodomestico");
        Console.WriteLine("4 Borrar Electrodomestico | 5 Modificar Electrodomestico | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearElectrodomesticoAsync(); break;
            case "2": await ListarElectrodomesticoAsync(); break;
            case "3": await BuscarElectrodomesticoAsync(); break;
            case "4": await BorrarElectrodomesticoAsync(); break;
            case "5": await ModificarElectrodomesticoAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static async Task OpcionesTipoComida()
    {
        Console.WriteLine("1 Crear TipoComida | 2 Listar TipoComidas | 3 Buscar TipoComida por ID");
        Console.WriteLine("4 Buscar TipoComida por Nombre | 5 Borrar TipoComida | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearTipoComidaAsync(); break;
            case "2": await ListarTipoComidaAsync(); break;
            case "3": await BuscarTipoComidaIdAsync(); break;
            case "4": await BuscarTipoComidaNombreAsync(); break;
            case "5": await BorrarTipoComidaAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static async Task OpcionesIngrediente()
    {
        Console.WriteLine("1 Crear Ingrediente | 2 Listar Ingredientes | 3 Buscar Ingrediente");
        Console.WriteLine("4 Borrar Ingrediente | 5 Modificar Ingrediente | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearIngredienteAsync(); break;
            case "2": await ListarIngredientesAsync(); break;
            case "3": await BuscarIngredienteAsync(); break;
            case "4": await BorrarIngredienteAsync(); break;
            case "5": await ModificarIngredienteAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static async Task OpcionesUnidad()
    {
        Console.WriteLine("1 Crear Unidad | 2 Listar Unidades | 3 Buscar Unidad");
        Console.WriteLine("4 Borrar Unidad | 5 Modificar Unidad | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearUnidadAsync(); break;
            case "2": await ListarUnidadesAsync(); break;
            case "3": await BuscarUnidadAsync(); break;
            case "4": await BorrarUnidadAsync(); break;
            case "5": await ModificarUnidadAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static async Task OpcionesFoto()
    {
        Console.WriteLine("1 Crear Foto | 2 Listar Fotos | 3 Buscar Foto");
        Console.WriteLine("4 Borrar Foto | 5 Modificar Foto | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            // case "1": await CrearFotoAsync(); break;
            case "2": await ListarFotosAsync(); break;
            case "3": await BuscarFotoAsync(); break;
            case "4": await BorrarFotoAsync(); break;
            // case "5": await ModificaFotoAsync(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    // ---------- Lectura de datos ----------

    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        // Sin esto, al cerrarse la entrada los bucles de lectura se repetirían para siempre
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException("Se ha cerrado la entrada");
    }

    static string? TextoONull(string s) => string.IsNullOrEmpty(s) ? null : s;

    static int LeerInt(string mensaje)
    {
        if (!int.TryParse(LeerTexto(mensaje), out int id))
            throw new ArgumentException("Escribe un entero.");
        return id;
    }

    static int? LeerIntONull(string mensaje)
        => int.TryParse(LeerTexto(mensaje), out int n) ? n : null;

    static int LeerId() => LeerInt("Id: ");

    static readonly string[] FormatosFecha = ["dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy"];

    // Devuelve null si se deja vacío
    static DateOnly? LeerFechaONull(string mensaje)
    {
        var texto = LeerTexto(mensaje);
        if (texto == "") return null;
        if (!DateOnly.TryParseExact(texto, FormatosFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            throw new ArgumentException("Escribe una fecha en formato DD/MM/AAAA.");
        return date;
    }

    static bool Confirmar(string pregunta)
        => LeerTexto($"{pregunta} (s/N): ").Equals("S", StringComparison.OrdinalIgnoreCase);

    // Muestra las opciones y deja elegir varias por id hasta que se introduce 0.
    // Los errores de entrada se avisan y se vuelve a preguntar.
    static List<int> ElegirVarios<T>(string nombre, List<T> opciones, Func<T, int> id, Func<T, string> texto)
    {
        var elegidos = new List<int>();
        Console.WriteLine(string.Join(" | ", opciones.Select(o => $"{id(o)} => {texto(o).Trim()}")));
        while (true)
        {
            if (!int.TryParse(LeerTexto($"Id de {nombre} (0 para terminar): "), out int n))
            {
                Console.WriteLine("Escribe un entero.");
                continue;
            }
            if (n == 0)
                break;
            if (!opciones.Any(o => id(o) == n))
                Console.WriteLine($"No existe ese {nombre}");
            else if (elegidos.Contains(n))
                Console.WriteLine("Ya lo has añadido");
            else
                elegidos.Add(n);
        }
        return elegidos;
    }

    static async Task<List<int>> ElegirElectrodomesticosAsync()
        => ElegirVarios("electrodoméstico", await ElectrodomesticoService.ListarAsync(),
            e => e.IdElectrodomestico, e => e.Nombre);

    static async Task<List<int>> ElegirTiposComidaAsync()
        => ElegirVarios("tipo de comida", await TipoComidaService.ListarAsync(),
            t => t.IdtipoComida, t => t.Nombre);

    static async Task MostrarDificultadesAsync()
    {
        var dificultades = await DificultadService.ListarAsync();
        Console.WriteLine(string.Join(" | ", dificultades.Select(d => $"{d.IdDificultad} => {d.Nombre}")));
    }

    // Pide líneas de ingrediente hasta que el usuario introduce 0.
    // Los errores de entrada se avisan y se vuelve a preguntar, sin perder lo ya introducido.
    static async Task<List<LineaIngredienteDto>> LeerLineasIngredienteAsync()
    {
        var ingredientes = await IngredienteService.ListarAsync();
        var unidades = await UnidadService.ListarAsync();
        var lineas = new List<LineaIngredienteDto>();

        while (true)
        {
            Console.WriteLine("Introduce el Id del ingrediente o 0 para terminar");
            Console.WriteLine(string.Join(" | ", ingredientes.Select(i => $"{i.IdIngrediente} => {i.Nombre}")));

            if (!int.TryParse(LeerTexto("Id: "), out int idIngrediente))
            {
                Console.WriteLine("Escribe un entero.");
                continue;
            }
            if (idIngrediente == 0)
                break;
            if (!ingredientes.Any(i => i.IdIngrediente == idIngrediente))
            {
                Console.WriteLine("Ese ingrediente no existe");
                continue;
            }
            if (lineas.Any(l => l.IdIngrediente == idIngrediente))
            {
                Console.WriteLine("No introduzcas ingredientes repetidos");
                continue;
            }

            Console.WriteLine("Introduce el Id de la unidad");
            Console.WriteLine(string.Join(" | ", unidades.Select(u => $"{u.IdUnidad} => {u.Nombre}")));
            if (!int.TryParse(LeerTexto("Id: "), out int idUnidad)
                || !unidades.Any(u => u.IdUnidad == idUnidad))
            {
                Console.WriteLine("Esa unidad no existe. Vuelve a introducir el ingrediente.");
                continue;
            }

            // Acepta "1,5" y "1.5" sea cual sea el idioma del sistema
            if (!double.TryParse(LeerTexto("Cantidad: ").Replace(',', '.'),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out double cantidad)
                || !double.IsFinite(cantidad) || cantidad <= 0)
            {
                Console.WriteLine("La cantidad debe ser un número mayor a 0 (p. ej. 1,5). Vuelve a introducir el ingrediente.");
                continue;
            }

            lineas.Add(new LineaIngredienteDto(idIngrediente, idUnidad, cantidad));
        }

        return lineas;
    }

    // ---------- Usuarios ----------

    static async Task CrearUsuarioAsync()
    {
        var u = new Usuario
        {
            NickName = LeerTexto("Nickname: "),
            Nombre = TextoONull(LeerTexto("Nombre: ")),
            Apellido = TextoONull(LeerTexto("Apellidos: ")),
            Email = LeerTexto("Correo: "),
            Password = LeerTexto("Password: "),
            FechaNacimiento = LeerFechaONull("Fecha de nacimiento (DD/MM/AAAA, vacío si no quieres darla): "),
            FkPais = LeerInt("Id del país: ")
        };
        var tipos = await TipoUsuarioService.ListarAsync();
        Console.WriteLine(string.Join(" | ", tipos.Select(t => $"{t.IdTipoUsuario} => {t.Nombre}")));
        u.FkTipoUsuario = LeerInt("Id del tipo de usuario: ");

        int id = await UsuarioService.CrearAsync(u);
        Console.WriteLine($"Usuario creado con id {id}");
    }

    static async Task ListarUsuariosAsync()
    {
        var list = await UsuarioService.ListarAsync();
        foreach (var user in list)
        {
            UsuarioService.Mostrar(user);
            Console.WriteLine();
        }
    }

    static async Task BuscarUsuarioAsync()
    {
        var user = await UsuarioService.BuscarAsync(LeerId());
        UsuarioService.Mostrar(user);
    }

    static async Task BorrarUsuarioAsync()
    {
        var user = await UsuarioService.BuscarAsync(LeerId());
        int recetas = await UsuarioService.ContarRecetasAsync(user.IdUsuario);
        var aviso = recetas > 0 ? $" y sus {recetas} receta(s)" : "";
        if (!Confirmar($"Vas a borrar al usuario \"{user.NickName}\"{aviso}. ¿Seguro?"))
        {
            Console.WriteLine("Borrado cancelado");
            return;
        }
        bool ok = await UsuarioService.BorrarAsync(user.IdUsuario);
        Console.WriteLine(ok ? "Usuario eliminado satisfactoriamente" : "No se ha podido eliminar el usuario");
    }

    static async Task ModificarUsuarioAsync()
    {
        Console.WriteLine("Introduce el id del usuario a modificar");
        int id = LeerId();
        Console.WriteLine("Deja vacio lo que no quieras modificar");

        var dto = new ModificarUsuarioDto
        {
            NickName = TextoONull(LeerTexto("Nickname: ")),
            Nombre = TextoONull(LeerTexto("Nombre: ")),
            Apellido = TextoONull(LeerTexto("Apellidos: ")),
            Email = TextoONull(LeerTexto("Correo: ")),
            Password = TextoONull(LeerTexto("Password: ")),
            FechaNacimiento = LeerFechaONull("Fecha de nacimiento (DD/MM/AAAA): "),
            FkPais = LeerIntONull("Id del país: ")
        };
        var tipos = await TipoUsuarioService.ListarAsync();
        Console.WriteLine(string.Join(" | ", tipos.Select(t => $"{t.IdTipoUsuario} => {t.Nombre}")));
        dto.FkTipoUsuario = LeerIntONull("Id del tipo de usuario: ");

        bool ok = await UsuarioService.ModificarAsync(id, dto);
        Console.WriteLine(ok ? "Usuario modificado" : "Usuario no encontrado");
    }

    static async Task CrearFavoritoAsync()
    {
        int idUsuario = LeerInt("Id del usuario: ");
        int idReceta = LeerInt("Id de la receta: ");
        await UsuarioService.CrearFavoritoAsync(idUsuario, idReceta);
        Console.WriteLine("Receta añadida a favoritos");
    }

    static async Task BorrarFavoritoAsync()
    {
        int idUsuario = LeerInt("Id del usuario: ");
        int idReceta = LeerInt("Id de la receta: ");
        bool ok = await UsuarioService.BorrarFavoritoAsync(idUsuario, idReceta);
        Console.WriteLine(ok ? "Receta quitada de favoritos" : "Esa receta no estaba en favoritos");
    }

    static async Task ListarFavoritosAsync()
    {
        var favoritas = await UsuarioService.ListarFavoritosAsync(LeerId());
        if (favoritas.Count == 0)
            Console.WriteLine("Este usuario no tiene favoritos");
        foreach (var receta in favoritas)
        {
            RecetaService.Mostrar(receta);
            Console.WriteLine();
        }
    }

    // ---------- Recetas ----------

    static async Task CrearRecetaAsync()
    {
        Console.WriteLine("Introduce el Id del usuario que va a crear la receta");
        var receta = new Receta
        {
            FkUsuario = LeerId(),
            Nombre = LeerTexto("Nombre de la receta: "),
            NumeroComensales = (short)LeerInt("Numero de comensales: "),
            TiempoElaboracion = LeerInt("Tiempo de elaboración (min): "),
            Elaboracion = LeerTexto("Introduce los pasos para hacer la receta: ")
        };
        await MostrarDificultadesAsync();
        receta.FkDificultad = LeerInt("Id de la dificultad: ");

        Console.WriteLine("Ingredientes (al menos uno):");
        foreach (var l in await LeerLineasIngredienteAsync())
            receta.RecetaIngrediente.Add(new RecetaIngrediente
                { FkIngrediente = l.IdIngrediente, FkUnidad = l.IdUnidad, Cantidad = l.Cantidad });

        Console.WriteLine("Electrodomésticos que necesita:");
        foreach (var id in await ElegirElectrodomesticosAsync())
            receta.RecetaElectrodomestico.Add(new RecetaElectrodomestico { FkElectrodomestico = id });

        Console.WriteLine("Tipos de comida:");
        foreach (var id in await ElegirTiposComidaAsync())
            receta.RecetaTipoComida.Add(new RecetaTipoComida { FkTipoComida = id });

        int idReceta = await RecetaService.CrearAsync(receta);
        Console.WriteLine($"Receta creada con id {idReceta}");
    }

    static async Task ListarRecetasAsync()
    {
        var list = await RecetaService.ListarAsync();
        foreach (var receta in list)
        {
            RecetaService.Mostrar(receta);
            Console.WriteLine();
        }
    }

    static async Task BuscarRecetaAsync()
    {
        var receta = await RecetaService.BuscarAsync(LeerId());
        RecetaService.Mostrar(receta);
    }

    static async Task BorrarRecetaAsync()
    {
        Console.WriteLine("Introduce el id de la receta a borrar");
        var receta = await RecetaService.BuscarAsync(LeerId());
        if (!Confirmar($"Vas a borrar la receta \"{receta.Nombre}\" con sus ingredientes, fotos y favoritos. ¿Seguro?"))
        {
            Console.WriteLine("Borrado cancelado");
            return;
        }
        bool ok = await RecetaService.BorrarAsync(receta.IdReceta);
        Console.WriteLine(ok ? "Receta borrada" : "Receta no encontrada");
    }

    static async Task ModificaRecetaAsync()
    {
        Console.WriteLine("Introduce el id de la receta a modificar");
        int id = LeerId();

        Console.WriteLine("Deja vacio lo que no quieras modificar");

        var dto = new ModificarRecetaDto
        {
            Nombre = TextoONull(LeerTexto("Nombre: ")),
            Elaboracion = TextoONull(LeerTexto("Elaboración: ")),
            NumeroComensales = short.TryParse(LeerTexto("Comensales: "), out var c) ? c : null,
            TiempoElaboracion = LeerIntONull("Tiempo (min): ")
        };
        await MostrarDificultadesAsync();
        dto.FkDificultad = LeerIntONull("Id Dificultad: ");

        if (Confirmar("¿Quieres modificar los ingredientes? Tendrás que introducir todos, nuevos y viejos"))
        {
            var lineas = await LeerLineasIngredienteAsync();
            if (lineas.Count > 0)
                dto.Ingredientes = lineas;
            else
                Console.WriteLine("No has introducido ingredientes: se mantienen los actuales");
        }

        if (Confirmar("¿Quieres modificar los electrodomésticos? Tendrás que introducir todos, nuevos y viejos"))
            dto.Electrodomesticos = await ElegirElectrodomesticosAsync();

        if (Confirmar("¿Quieres modificar los tipos de comida? Tendrás que introducir todos, nuevos y viejos"))
            dto.TiposComida = await ElegirTiposComidaAsync();

        bool ok = await RecetaService.ModificarAsync(id, dto);
        Console.WriteLine(ok ? "Receta modificada" : "Receta no encontrada");
    }

    // ---------- Tipos de comida ----------

    static async Task ListarTipoComidaAsync()
    {
        var list = await TipoComidaService.ListarAsync();
        foreach (var tipo in list)
            TipoComidaService.Mostrar(tipo);
    }

    static async Task BuscarTipoComidaNombreAsync()
    {
        var nombre = LeerTexto("Nombre: ");
        var tipo = await TipoComidaService.BuscarPorNombreAsync(nombre);
        TipoComidaService.Mostrar(tipo);
    }

    static async Task BuscarTipoComidaIdAsync()
    {
        var tipo = await TipoComidaService.BuscarPorIdAsync(LeerId());
        TipoComidaService.Mostrar(tipo);
    }

    static async Task CrearTipoComidaAsync()
    {
        var tipo = new TipoComida
        {
            Nombre = LeerTexto("Nombre: ")
        };
        int id = await TipoComidaService.CrearAsync(tipo);
        Console.WriteLine($"Tipo de comida creado con id {id}");
    }

    static async Task BorrarTipoComidaAsync()
    {
        bool ok = await TipoComidaService.BorrarAsync(LeerId());
        Console.WriteLine(ok ? "Tipo de comida borrado" : "Tipo de comida no encontrado");
    }

    // ---------- Electrodomésticos ----------

    static async Task ListarElectrodomesticoAsync()
    {
        var list = await ElectrodomesticoService.ListarAsync();
        foreach (var electro in list)
            ElectrodomesticoService.Mostrar(electro);
    }

    static async Task BuscarElectrodomesticoAsync()
    {
        var electro = await ElectrodomesticoService.BuscarAsync(LeerId());
        ElectrodomesticoService.Mostrar(electro);
    }

    static async Task CrearElectrodomesticoAsync()
    {
        var e = new Electrodomestico
        {
            Nombre = LeerTexto("Nombre: ")
        };
        int id = await ElectrodomesticoService.CrearAsync(e);
        Console.WriteLine($"Electrodoméstico creado con id {id}");
    }

    static async Task BorrarElectrodomesticoAsync()
    {
        bool ok = await ElectrodomesticoService.BorrarAsync(LeerId());
        Console.WriteLine(ok ? "Electrodoméstico borrado" : "Electrodoméstico no encontrado");
    }

    static async Task ModificarElectrodomesticoAsync()
    {
        int id = LeerId();
        var e = new Electrodomestico
        {
            IdElectrodomestico = id,
            Nombre = LeerTexto("Nombre: ")
        };
        bool ok = await ElectrodomesticoService.ModificarElectrodomestico(id, e);
        Console.WriteLine(ok ? "Electrodoméstico modificado" : "Electrodoméstico no encontrado");
    }

    // ---------- Ingredientes ----------

    static async Task ListarIngredientesAsync()
    {
        foreach (var i in await IngredienteService.ListarAsync())
            IngredienteService.Mostrar(i);
    }

    static async Task BuscarIngredienteAsync()
        => IngredienteService.Mostrar(await IngredienteService.BuscarAsync(LeerId()));

    static async Task CrearIngredienteAsync()
    {
        int id = await IngredienteService.CrearAsync(new Ingrediente { Nombre = LeerTexto("Nombre: ") });
        Console.WriteLine($"Ingrediente creado con id {id}");
    }

    static async Task BorrarIngredienteAsync()
    {
        bool ok = await IngredienteService.BorrarAsync(LeerId());
        Console.WriteLine(ok ? "Ingrediente borrado" : "Ingrediente no encontrado");
    }

    static async Task ModificarIngredienteAsync()
    {
        int id = LeerId();
        bool ok = await IngredienteService.ModificarIngrediente(id, new Ingrediente { Nombre = LeerTexto("Nombre: ") });
        Console.WriteLine(ok ? "Ingrediente modificado" : "Ingrediente no encontrado");
    }

    // ---------- Unidades ----------

    static async Task ListarUnidadesAsync()
    {
        foreach (var u in await UnidadService.ListarAsync())
            UnidadService.Mostrar(u);
    }

    static async Task BuscarUnidadAsync()
        => UnidadService.Mostrar(await UnidadService.BuscarIdAsync(LeerId()));

    static async Task CrearUnidadAsync()
    {
        int id = await UnidadService.CrearAsync(new Unidad { Nombre = LeerTexto("Nombre: ") });
        Console.WriteLine($"Unidad creada con id {id}");
    }

    static async Task BorrarUnidadAsync()
    {
        bool ok = await UnidadService.BorrarAsync(LeerId());
        Console.WriteLine(ok ? "Unidad borrada" : "Unidad no encontrada");
    }

    static async Task ModificarUnidadAsync()
    {
        int id = LeerId();
        bool ok = await UnidadService.ModificarAsync(id, new Unidad { Nombre = LeerTexto("Nombre: ") });
        Console.WriteLine(ok ? "Unidad modificada" : "Unidad no encontrada");
    }

    // ---------- Fotos ----------
    static async Task ListarFotosAsync()
    {
        foreach (var f in await FotoService.ListarAsync())
            FotoService.Mostrar(f);
    }
    static async Task BuscarFotoAsync()
        => FotoService.Mostrar(await FotoService.BuscarIdAsync(LeerId()));
    /*
    static async Task CrearFotoAsync()
    {
        int id = await FotoService.CrearAsync(new Foto { Nombre = LeerTexto("Nombre") });
        Console.WriteLine($"Foto creada con id {id}");
    }
    */
    static async Task BorrarFotoAsync()
    {
        bool ok = await FotoService.BorrarAsync(LeerId());
        Console.WriteLine(ok ? "Foto borrada" : "Foto no encontrada");
    }
    /*
    static async Task ModificaFotoAsync()
    {
        int id = LeerId();
        bool ok = await FotoService.ModificarAsync(id, new Foto { Nombre = LeerTexto("Nombre") });
        Console.WriteLine(ok ? "Foto modificada" : "Foto no encontrada");
    }
    */
}
