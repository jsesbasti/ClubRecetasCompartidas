using DAL.Datos;
using DAL.Models;
using DAL.Validators;

namespace DAL.Services
{
    public static class FotoServices
    {
        public static void Mostrar(Foto u)
            => Console.WriteLine($"{u.IdRecetaFoto} => {u.Nombre}");

        public static async Task<List<Foto>> ListarAsync()
            => await FotoDato.ListarAsync();

        public static async Task<Foto> BuscarIdAsync(int id)
        {
            Validar.Id(id);
            return await FotoDato.BuscarIdAsync(id);
        }

        public static async Task<int> CrearAsync(Foto foto)
        {
            Validar.Texto(foto.Nombre, 50, true);
            return await FotoDato.CrearAsync(foto);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await FotoDato.BorrarAsync(id);
        }

        public static async Task<bool> ModificarAsync(int id, Foto u)
        {
            Validar.Id(id);
            Validar.Texto(u.Nombre, 50, true);
            return await FotoDato.ModificarAsync(id, u);
        }
    }
}
