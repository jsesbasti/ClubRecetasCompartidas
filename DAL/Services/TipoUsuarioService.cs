using DAL.Datos;
using DAL.Models;
using DAL.Validators;
using static System.Net.Mime.MediaTypeNames;
namespace DAL.Services

{
    public static class TipoUsuarioService
    {
        public static void Mostrar(TipoUsuario r)
        {
            Console.WriteLine(r.IdTipoUsuario);
            Console.WriteLine(r.Nombre);
        }

        public static async Task<List<TipoUsuario>> ListarAsync()
            => await TipoUsuarioDato.ListarAsync();
    }
}
