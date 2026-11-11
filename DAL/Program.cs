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
        await UsuariosService.CrearAsync(u);
    }

    static async Task ListarUsuarios()
    {
        var list = await UsuariosService.ListarAsync();
        foreach (var user in list)
            UsuariosService.Mostrar(user);
    }

    static async Task BuscarUsuario()
    {
        var user = await UsuariosService.BuscarAsync(LeerId());
        UsuariosService.Mostrar(user);
    }
    
    static async Task BorrarUsuario()
    {
        var user = await UsuariosService.BorrarAsync(LeerId());
        if (!user)
        {
            Console.WriteLine("No se ha podido eliminar el usuario");
            return;
        }
        Console.WriteLine("Usuario eliminado satisfactoriamente");
    }
    
    static async Task ListarRecetas()
    {
        var list = await RecetasService.ListarAsync();
        foreach (var receta in list)
            RecetasService.Mostrar(receta);
    }

}