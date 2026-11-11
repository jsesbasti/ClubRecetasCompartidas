using DAL.DTOs;
using DAL.Services;
using DAL.Models;

namespace DAL;

static class Program
{
    public static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("1 Opciones Usuario | 2 Opciones Recetas");
            Console.WriteLine("0 Salir");
            string opcion = LeerTexto("Opción: ");
            if (opcion == "0") break;
            try
            {
                switch (opcion)
                {
                    case "1": await OpcionesUsuario(); break;
                    case "2": await OpcionesReceta(); break;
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
            case "1": await CrearUsuario(); break;
            case "2": await ListarUsuarios(); break;
            case "3": await BuscarUsuario(); break;
            case "4": await BorrarUsuario(); break;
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
            // case "1": await CrearReceta(); break;
            case "2": await ListarRecetas(); break;
            // case "3": await BuscarReceta(); break;
            // case "4": await BorrarReceta(); break;
            // case "5": await ModificaReceta(); break;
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

    static async Task CrearUsuario()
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

    static async Task ListarUsuarios()
    {
        var list = await UsuarioService.ListarAsync();
        foreach (var user in list)
            UsuarioService.Mostrar(user);
    }

    static async Task BuscarUsuario()
    {
        var user = await UsuarioService.BuscarAsync(LeerId());
        UsuarioService.Mostrar(user);
    }
    
    static async Task BorrarUsuario()
    {
        var user = await UsuarioService.BorrarAsync(LeerId());
        if (!user)
        {
            Console.WriteLine("No se ha podido eliminar el usuario");
            return;
        }
        Console.WriteLine("Usuario eliminado satisfactoriamente");
    }
    
    static async Task ListarRecetas()
    {
        var list = await RecetaService.ListarAsync();
        foreach (var receta in list)
            RecetaService.Mostrar(receta);
    }

    // static async Task ModificaReceta()
    // {
    //     Console.WriteLine("Introduce el id de la receta a modificar");
    //     int id = LeerId();
    //
    //     Console.WriteLine("Deja vacio lo que no quieras modificar");
    //
    //     var dto = new ModificarRecetaDto
    //     {
    //         Nombre = TextoONull(LeerTexto("Nombre: ")),
    //         Elaboracion = TextoONull(LeerTexto("Elaboración: ")),
    //         NumeroComensales = short.TryParse(LeerTexto("Comensales: "), out var c) ? c : null,
    //         TiempoElaboracion = int.TryParse(LeerTexto("Tiempo (min): "), out var t) ? t : null,
    //         FkDificultad = int.TryParse(LeerTexto("Id Dificultad: "), out var d) ? d : null
    //     };
    //
    //     // Console.WriteLine("Quieres modificar los ingredientes de la receta?");
    //     // Console.WriteLine("Tendrás que introducir todos los ingredientes nuevos y viejos (s/N): ");
    //     // string? s = Console.ReadLine();
    //     // var listIngredients = new List<LineaIngredienteDto>();
    //     // if (s is not null && s.ToUpperInvariant() == "S")
    //     // {
    //     //     while (true)
    //     //     {
    //     //         var cantidad = double.TryParse(LeerTexto("Cantidad del ingrediente: "), out double cant)
    //     //             ? cant
    //     //             : throw new InvalidOperationException(
    //     //                 "Debes introducir un numero (puede ser decimal con formato 1,00)");
    //     //         var idIngrediente = await LeerIdIngrediente();
    //     //         var idUnidad = await LeerIdUnidad();
    //     //         var ingradienteDto = new LineaIngredienteDto(idIngrediente, idUnidad, cantidad);
    //     //         listIngredients.Add(ingradienteDto);
    //     //     }    
    //     // }
    //     //
    //     // Console.WriteLine("Quieres modificar los electrodomesticos de la receta?");
    //     // Console.WriteLine("Tendrás que introducir todos los ingredientes nuevos y viejos (s/N): ");
    //     // s = Console.ReadLine();
    //     // var listElectrodomesticos= new List<LineaIngredienteDto>();
    //     // if (s is not null && s.ToUpperInvariant() == "S")
    //     // {
    //     //     while (true)
    //     //     {
    //     //         var cantidad = double.TryParse(LeerTexto("Cantidad del ingrediente: "), out double cant)
    //     //             ? cant
    //     //             : throw new InvalidOperationException(
    //     //                 "Debes introducir un numero (puede ser decimal con formato 1,00)");
    //     //         var idIngrediente = await LeerIdIngrediente();
    //     //         var idUnidad = await LeerIdUnidad();
    //     //         var ingradienteDto = new LineaIngredienteDto(idIngrediente, idUnidad, cantidad);
    //     //         listIngredients.Add(ingradienteDto);
    //     //     }    
    //     }
    //
    //     if (listIngredients.Count > 0)
    //         dto.Ingredientes = listIngredients;
    //
    //     bool ok = await RecetaService.ModificarAsync(id, dto);
    //     Console.WriteLine(ok ? "Receta modificada" : "Receta no encontrada");
    // }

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

    static string? TextoONull(string s) => string.IsNullOrEmpty(s) ? null : s;
    
    public static async Task ListarElectrodomesticoAsync()  
    {
        var list = await ElectrodomesticoService.ListarAsync();
        foreach (var electro in list)
            ElectrodomesticoService.Mostrar(electro);
    }

    public static async Task CrearElectrodomesticoAsync()
    {
        var e = new Electrodomestico
        {
            Nombre = LeerTexto("Nombre: ")
        };
        await ElectrodomesticoService.CrearAsync(e);
    }

    public static async Task BorrarElectrodomesticoAsync()
    {
        int id = LeerId();
        await ElectrodomesticoService.BorrarAsync(id);
    }

    public static async Task ModificarElectrodomestico()
    {
        int id = LeerId();
        var e = new Electrodomestico
        {
            IdElectrodomestico = id,
            Nombre = LeerTexto("Nombre: ")
        };
        await ElectrodomesticoService.ModificarElectrodomestico(id, e);
    }

    public static async Task ListarDificultad() 
    {
        var list = await DificultadService.ListarAsync();
        foreach (var dificultad in list)
            DificultadService.Mostrar(dificultad);
    }
}