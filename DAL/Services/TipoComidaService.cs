using DAL.Datos;
using DAL.Models;
using DAL.Validators;

namespace DAL.Services
{
    public static class TipoComidaService
    {
        // Nombre es nchar(50) en la BD: viene relleno de espacios
        public static void Mostrar(TipoComida t)
            => Console.WriteLine($"{t.IdtipoComida} => {t.Nombre.Trim()}");

        public static async Task<List<TipoComida>> ListarAsync()
            => await TipoComidaDato.ListarAsync();

        public static async Task<TipoComida> BuscarPorIdAsync(int id)
        {
            Validar.Id(id);
            return await TipoComidaDato.BuscarPorIdAsync(id);
        }

        public static async Task<TipoComida> BuscarPorNombreAsync(string nombre)
        {
            Validar.Texto(nombre, 50, true);
            return await TipoComidaDato.BuscarPorNombreAsync(nombre);
        }

        public static async Task<int> CrearAsync(TipoComida tipo)
        {
            Validar.Texto(tipo.Nombre, 50, true);
            if (await TipoComidaDato.ExisteNombreAsync(tipo.Nombre))
                throw new InvalidOperationException("Ya existe un tipo de comida con ese nombre.");
            return await TipoComidaDato.CrearAsync(tipo);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await TipoComidaDato.BorrarAsync(id);
        }
    }
}
