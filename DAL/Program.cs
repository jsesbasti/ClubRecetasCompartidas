using System.Diagnostics;
using DAL.Services;
using DAL.Models;

namespace DAL;

public class Program
{
    public static async Task Main()
    {
        while (true)
        {
            Console.WriteLine("1 CrearUsuario | 2 Listar Usuarios | 3 Listar Recetas");
            Console.WriteLine("4 Alta | 5 Salario | 6 Borrar");
            Console.WriteLine("0 Salir");

            Console.WriteLine("F Listar Electrodomesticos | G Crear Electrodomestico | H Borrar Electrodomestico | I Modificar Electrodomestico");

            Console.WriteLine("D Listar Dificultad");

            Console.WriteLine("K Listar Ingredientes | L Crear Ingrediente | M Borrar Ingrediente | N Modificar Ingrediente");

            Console.WriteLine("O Listar Tipo de Usuario");

            string opcion = LeerTexto("Opción: ");
            if (opcion == "0") break;
            try
            {
                switch (opcion)
                {
                    case "1": await CrearUsuario(); break;
                    case "2": await ListarUsuarios(); break;
                    case "3": await ListarRecetas(); break;

                    case "F": await ListarElectrodomesticoAsync(); break;
                    case "G": await CrearElectrodomesticoAsync(); break;
                    case "H": await BorrarElectrodomesticoAsync(); break;   
                    case "I": await ModificarElectrodomestico(); break;
                    case "D": await ListarDificultad(); break;

                    case "K": await ListarIngredienteAsync(); break;
                    case "L": await CrearIngredienteAsync(); break;
                    case "M": await BorrarIngredienteAsync(); break;
                    case "N": await ModificarIngredienteAsync(); break;

                    case "O": await ListarTipoUsuarioAsync(); break;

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

    private static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()?.Trim() ?? "";
    }
    private static int LeerId()
    {
        if (!int.TryParse(LeerTexto("Id: "), out int id))
            throw new ArgumentException("Escribe un entero.");
        return id;
    }

    private static DateOnly LeerFecha(string tipo)
    {
        if (!DateOnly.TryParseExact(LeerTexto($"Fecha {tipo}"), new[] {"dd/MM/yyy", "dd-MM-yyyy", "MM-dd-yyyy", "MM/dd/yyyy" }, out DateOnly date))
            throw new ArgumentException("Escribe una fecha en formato MM/DD/YYYY.");
        return date;
    }

    public static async Task CrearUsuario()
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
        await UsuariosService.CrearAsync(u);
    }

    public static async Task ListarUsuarios()
    {
        var list = await UsuariosService.ListarAsync();
        foreach (var user in list)
            UsuariosService.Mostrar(user);
    }
    public static async Task ListarRecetas()
    {
        var list = await RecetasService.ListarAsync();
        foreach (var receta in list)
            RecetasService.Mostrar(receta);
    }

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

    
    public static async Task ListarIngredienteAsync()  
    {
        var list = await IngredienteService.ListarAsync();
        foreach (var ingrediente in list)
            IngredienteService.Mostrar(ingrediente);
    }
    
    public static async Task CrearIngredienteAsync()
    {
        var i = new Ingrediente
        {
            Nombre = LeerTexto("Nombre: ")
        };
        await IngredienteService.CrearAsync(i);
    }
    

    public static async Task BorrarIngredienteAsync()
    {
        int id = LeerId();
        await IngredienteService.BorrarAsync(id);
    }

    
    public static async Task ModificarIngredienteAsync()
    {
        int id = LeerId();
        var i = new Ingrediente
        {
            IdIngrediente = id,
            Nombre = LeerTexto("Nombre: ")
        };
        await IngredienteService.ModificarIngrediente(id, i);
    }

    public static async Task ListarTipoUsuarioAsync()
    {
        var list = await TipoUsuarioService.ListarAsync();
        foreach (var tipo in list)
            TipoUsuarioService.Mostrar(tipo);
    }
}