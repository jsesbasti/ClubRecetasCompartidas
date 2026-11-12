using DAL.Datos;
using DAL.DTOs;
using DAL.Models;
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

        public static async Task<int> ContarRecetasAsync(int id)
        {
            Validar.Id(id);
            return await UsuarioDato.ContarRecetasAsync(id);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await UsuarioDato.BorrarAsync(id);
        }

        public static async Task<bool> ModificarAsync(int id, ModificarUsuarioDto dto)
        {
            Validar.Id(id);
            if (dto.NickName is not null)        Validar.Texto(dto.NickName, 20, true);
            if (dto.Password is not null)        Validar.Texto(dto.Password, 100, true);
            if (dto.Nombre is not null)          Validar.Texto(dto.Nombre, 50, false);
            if (dto.Apellido is not null)        Validar.Texto(dto.Apellido, 50, false);
            if (dto.Email is not null)           Validar.Texto(dto.Email, 50, true);
            if (dto.FechaNacimiento is not null) Validar.Fecha(dto.FechaNacimiento, false);
            if (dto.FkPais is not null)          Validar.Id(dto.FkPais.Value);
            if (dto.FkTipoUsuario is not null)   Validar.Id(dto.FkTipoUsuario.Value);
            return await UsuarioDato.ModificarAsync(id, dto);
        }

        public static async Task<int> CrearFavoritoAsync(int idUsuario, int idReceta)
        {
            Validar.Id(idUsuario);
            Validar.Id(idReceta);
            return await UsuarioDato.CrearFavoritoAsync(idUsuario, idReceta);
        }

        public static async Task<bool> BorrarFavoritoAsync(int idUsuario, int idReceta)
        {
            Validar.Id(idUsuario);
            Validar.Id(idReceta);
            return await UsuarioDato.BorrarFavoritoAsync(idUsuario, idReceta);
        }

        public static async Task<List<Receta>> ListarFavoritosAsync(int idUsuario)
        {
            Validar.Id(idUsuario);
            return await UsuarioDato.ListarFavoritosAsync(idUsuario);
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
            Console.WriteLine($"Fecha de nacimiento: {u.FechaNacimiento?.ToString("dd/MM/yyyy") ?? "No registrada"}");
            Console.WriteLine($"Registrado en: {u.FechaRegistro:dd/MM/yyyy}");
        }
    }
}
