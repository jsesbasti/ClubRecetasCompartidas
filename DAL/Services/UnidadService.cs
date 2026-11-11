using DAL.Datos;
using DAL.Models;
using DAL.Validators;

namespace DAL.Services
{
    public static class UnidadService
    {
        public static void Mostrar(Unidad u)
            => Console.WriteLine($"{u.IdUnidad} => {u.Nombre}");

        public static async Task<List<Unidad>> ListarAsync()
            => await UnidadDato.ListarAsync();

        public static async Task<Unidad> BuscarIdAsync(int id)
        {
            Validar.Id(id);
            return await UnidadDato.BuscarIdAsync(id);
        }

        public static async Task<int> CrearAsync(Unidad unidad)
        {
            Validar.Texto(unidad.Nombre, 50, true);
            return await UnidadDato.CrearAsync(unidad);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await UnidadDato.BorrarAsync(id);
        }

        public static async Task<bool> ModificarAsync(int id, Unidad u)
        {
            Validar.Id(id);
            Validar.Texto(u.Nombre, 50, true);
            return await UnidadDato.ModificarAsync(id, u);
        }
    }
}
