using DAL.DTOs;
using DAL.Services;
using DAL.Models;

namespace DAL;

static class Program
{
    static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("1 Opciones Usuarios | 2 Opciones Recetas | 3 Opciones Electrodomesticos");
            Console.WriteLine("0 Salir");
            string opcion = LeerTexto("Opción: ");
            if (opcion == "0") break;
            try
            {
                switch (opcion)
                {
                    case "1": await OpcionesUsuario(); break;
                    case "2": await OpcionesReceta(); break;
                    case "3": await OpcionesElectrodomestico(); break;
                    case "4": await OpcionesTipoComida(); break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }

    static async Task OpcionesUsuario()
    {
        Console.WriteLine("1 Crear Usuario | 2 Listar Usuarios | 3 Buscar Usuario");
        Console.WriteLine("4 Borrar Usuario | 5 Modificar Usuario | 0 Volver al menú");
        string opcion = LeerTexto("Opción: ");
        if (opcion == "0") return;
        switch (opcion)
        {
            case "1": await CrearUsuarioAsync(); break;
            case "2": await ListarUsuariosAsync(); break;
            case "3": await BuscarUsuarioAsync(); break;
            case "4": await BorrarUsuarioAsync(); break;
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
            // case "4": await BorrarRecetaAsync(); break;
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
    
    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()?.Trim() ?? "";
    }
    
    static int LeerInt(string mensaje)
    {
        if (!int.TryParse(LeerTexto(mensaje), out int id))
            throw new ArgumentException("Escribe un entero.");
        return id;
    }
    
    
    static int LeerId()
    {
        if (!int.TryParse(LeerTexto("Id: "), out int id))
            throw new ArgumentException("Escribe un entero.");
        return id;
    }

    static DateOnly LeerFecha(string tipo)
    {
        if (!DateOnly.TryParseExact(LeerTexto($"Fecha {tipo}"), new[] {"dd/MM/yyy", "dd-MM-yyyy", "MM-dd-yyyy", "MM/dd/yyyy" }, out DateOnly date))
            throw new ArgumentException("Escribe una fecha en formato MM/DD/YYYY.");
        return date;
    }

    static async Task CrearUsuarioAsync()
    {
        var u = new Usuario
        {
            NickName = LeerTexto("Nickname: "),
            Nombre = LeerTexto("Nombre: "),
            Apellido = LeerTexto("Apellidos: "),
            Email = LeerTexto("Correo: "),
            Password = LeerTexto("Password: "),
            FechaNacimiento = LeerFecha("Nacimiento: "),
            //FkPais = await PaisesService.BuscarNombre(LeerTexto("Pais: ")),
            //FkTipoUsuario = await PaisesService.BuscarNombre(LeerTexto("Tipo de usuario: ")),
            FkPais = LeerId(),
            FkTipoUsuario = LeerId()
        };
        await UsuarioService.CrearAsync(u);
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
        var user = await UsuarioService.BorrarAsync(LeerId());
        if (!user)
        {
            Console.WriteLine("No se ha podido eliminar el usuario");
            return;
        }
        Console.WriteLine("Usuario eliminado satisfactoriamente");
    }
    
    static async Task BuscarRecetaAsync()
    {
        var receta = await RecetaService.BuscarAsync(LeerId());
        RecetaService.Mostrar(receta);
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
    // tipo comida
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
        var id = LeerId();
        var tipo = await TipoComidaService.BuscarPorIdAsync(id);
        TipoComidaService.Mostrar(tipo);
    }   
    static async Task CrearTipoComidaAsync()
    {
        var tipo = new TipoComida
        {
            Nombre = LeerTexto("Nombre: ")
        };
        await TipoComidaService.CrearAsync(tipo);
    }   
    static async Task BorrarTipoComidaAsync()
    {
        var id = LeerId();
        await TipoComidaService.BorrarAsync(id);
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
            TiempoElaboracion = int.TryParse(LeerTexto("Tiempo (min): "), out var t) ? t : null,
            FkDificultad = int.TryParse(LeerTexto("Id Dificultad: "), out var d) ? d : null,
            // Ingredientes = new List<LineaIngredienteDto>
            // {
            //     new LineaIngredienteDto(1, 1, 1)
            // }
        };
        // Console.WriteLine("Quieres modificar los ingredientes de la receta?");
        // Console.WriteLine("Tendrás que introducir todos los ingredientes nuevos y viejos (s/N): ");
        // string? s = Console.ReadLine();
        // var listIngredients = new List<LineaIngredienteDto>();
        // if (s is not null && s.ToUpperInvariant() == "S")
        // {
        //     while (true)
        //     {
        //         var cantidad = double.TryParse(LeerTexto("Cantidad del ingrediente: "), out double cant)
        //             ? cant
        //             : throw new InvalidOperationException(
        //                 "Debes introducir un numero (puede ser decimal con formato 1,00)");
        //         var idIngrediente = await LeerIdIngrediente();
        //         var idUnidad = await LeerIdUnidad();
        //         var ingradienteDto = new LineaIngredienteDto(idIngrediente, idUnidad, cantidad);
        //         listIngredients.Add(ingradienteDto);
        //     }    
        // }
        
        Console.WriteLine("Quieres modificar los electrodomesticos de la receta?");
        Console.WriteLine("Tendrás que introducir todos los ingredientes nuevos y viejos (s/N): ");
        var s = Console.ReadLine();
        var listElectrodomesticos= new List<int>();
        if (s is not null && s.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            var electrodomesticos = await ElectrodomesticoService.ListarAsync();
            while (true)
            {
                Console.WriteLine("Introduce el Id del electrodomestico que necesitas o 0 para continuar");
                foreach (var e in electrodomesticos)
                {
                    ElectrodomesticoService.Mostrar(e);
                    Console.Write(" | ");
                }
                Console.WriteLine();
                int idElectrodomestico = LeerId();
                if (idElectrodomestico == 0)
                    break;
                if (listElectrodomesticos.Contains(idElectrodomestico))
                    Console.WriteLine("No introduzcas electrodomesticos repetidos");
                else
                    listElectrodomesticos.Add(idElectrodomestico);
            }
        }

        if (listElectrodomesticos.Count > 0)
            dto.Electrodomesticos = listElectrodomesticos;
    
        bool ok = await RecetaService.ModificarAsync(id, dto);
        Console.WriteLine(ok ? "Receta modificada" : "Receta no encontrada");
    }

    // static async Task<int> LeerIdIngrediente()
    // {
    //     await IngredienteService.ListarAsync();
    //     Console.WriteLine("Introduce el numero del ingrediente");
    //     int id = LeerId();
    //     return id;
    // }
    //
    // static async Task<int> LeerIdUnidad()
    // {
    //     await UnidadService.ListarAsync();
    //     Console.WriteLine("Introduce el numero de la unidad");
    //     int id = LeerId();
    //     return id;
    // }
    //
    // static async Task<int> LeerIdUnidad()
    // {
    //     await UnidadService.ListarAsync();
    //     Console.WriteLine("Introduce el numero de la unidad");
    //     int id = LeerId();
    //     return id;
    // }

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
        var listElectrodomesticos= new List<int>();
        var electrodomesticos = await ElectrodomesticoService.ListarAsync();
        while (true)
        {
            Console.WriteLine("Introduce el Id del electrodomestico que necesitas o 0 para continuar");
            foreach (var e in electrodomesticos)
            {
                ElectrodomesticoService.Mostrar(e);
                Console.Write(" | ");
            }
            Console.WriteLine();
            int idElectrodomestico = LeerId();
            if (idElectrodomestico == 0)
                break;
            if (listElectrodomesticos.Contains(idElectrodomestico))
                Console.WriteLine("No introduzcas electrodomesticos repetidos");
            else
                listElectrodomesticos.Add(idElectrodomestico);
        }
    }
    
    static string? TextoONull(string s) => string.IsNullOrEmpty(s) ? null : s;
    
    static async Task ListarElectrodomesticoAsync()  
    {
        var list = await ElectrodomesticoService.ListarAsync();
        foreach (var electro in list)
            ElectrodomesticoService.Mostrar(electro);
    }

    static async Task CrearElectrodomesticoAsync()
    {
        var e = new Electrodomestico
        {
            Nombre = LeerTexto("Nombre: ")
        };
        await ElectrodomesticoService.CrearAsync(e);
    }

    static async Task BorrarElectrodomesticoAsync()
    {
        int id = LeerId();
        await ElectrodomesticoService.BorrarAsync(id);
    }

    static async Task ModificarElectrodomesticoAsync()
    {
        int id = LeerId();
        var e = new Electrodomestico
        {
            IdElectrodomestico = id,
            Nombre = LeerTexto("Nombre: ")
        };
        await ElectrodomesticoService.ModificarElectrodomestico(id, e);
    }

    static async Task ListarDificultad() 
    {
        var list = await DificultadService.ListarAsync();
        foreach (var dificultad in list)
            DificultadService.Mostrar(dificultad);
    }
}