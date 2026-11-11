using DAL.Models;
using DAL.Datos;
using DAL.Validators;

namespace DAL.Services
{
    public static class UsuarioService
    {
        public static async Task<List<Usuario>> ListarAsync()
            => await UsuarioDato.ListarAsync();

        public static async Task<int> CrearAsync(Usuario u)
        {
            ValidarUsuario(u);
            return await UsuarioDato.CrearAsync(u);
        }

        public static async Task<Usuario> BuscarAsync(int id)
        {
            Validar.Id(id);
            return await UsuarioDato.BuscarAsync(id);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await UsuarioDato.BorrarAsync(id);
        }

        private static void ValidarUsuario(Usuario u)
        {
            Validar.Texto(u.NickName, 20, true);
            Validar.Texto(u.Password, 100, true);
            Validar.Texto(u.Nombre, 50, false);
            Validar.Texto(u.Apellido, 50, false);
            Validar.Texto(u.Email, 50, true);
            Validar.Fecha(u.FechaNacimiento, false);
            Validar.Id(u.FkTipoUsuario);
            Validar.Id(u.FkPais);
        }

        public static void Mostrar(Usuario u)
        {
            Console.WriteLine($"IdUsuario: {u.IdUsuario} | Nickname: {u.NickName}");
            Console.WriteLine($"Nombre: {u.Nombre}");
            Console.WriteLine($"Apellido: {u.Apellido ?? "Apellido no registrado"}");
            Console.WriteLine($"Email: {u.Email}");
            Console.WriteLine($"Fecha de nacimiento: {u.FechaNacimiento}");
            Console.WriteLine($"Registrado en: {u.FechaRegistro}");
            Console.WriteLine();
        }
    }
}
