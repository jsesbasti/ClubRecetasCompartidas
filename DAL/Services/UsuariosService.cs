using DAL.Models;
using DAL.Datos;
using DAL.Validators;

namespace DAL.Services
{
    public static class UsuariosService
    {
        public static async Task<List<Usuario>> ListarAsync()
            => await Usuarios.ListarAsync();

        public static async Task<int> CrearAsync(Usuario u)
        {
            ValidarUsuario(u);
            return await Usuarios.CrearAsync(u);
        }

        public static async Task<Usuario> BuscarAsync(int id)
        {
            Validar.Id(id);
            return await Usuarios.BuscarAsync(id);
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
            Console.WriteLine(u.NickName);
            Console.WriteLine(u.Nombre);
            Console.WriteLine(u.Apellido ?? "Apellido no registrado");
            Console.WriteLine(u.Email);
            Console.WriteLine(u.IdUsuario);
            Console.WriteLine(u.FechaRegistro);
        }
    }
}
