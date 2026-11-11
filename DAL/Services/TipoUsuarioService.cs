using DAL.Datos;
using DAL.Models;

namespace DAL.Services
{
    public static class TipoUsuarioService
    {
        public static void Mostrar(TipoUsuario t)
            => Console.WriteLine($"{t.IdTipoUsuario} => {t.Nombre}");

        public static async Task<List<TipoUsuario>> ListarAsync()
            => await TipoUsuarioDato.ListarAsync();
    }
}
