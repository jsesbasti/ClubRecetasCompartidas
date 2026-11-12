using DAL.Datos;
using DAL.Models;
using DAL.Validators;

namespace DAL.Services
{
    public static class ElectrodomesticoService
    {
        public static void Mostrar(Electrodomestico e)
            => Console.WriteLine($"{e.IdElectrodomestico} => {e.Nombre}");

        public static async Task<List<Electrodomestico>> ListarAsync()
            => await ElectrodomesticoDato.ListarAsync();

        public static async Task<Electrodomestico> BuscarAsync(int id)
        {
            Validar.Id(id);
            return await ElectrodomesticoDato.BuscarAsync(id);
        }
        public static async Task<int> BuscarPorNombreAsync(string nombre)
        {
            Validar.Texto(nombre, 50, true);
            return await ElectrodomesticoDato.BuscarNombreAsync(nombre);
        }
        public static async Task<int> CrearAsync(Electrodomestico e)
        {
            Validar.Texto(e.Nombre, 50, true);
            return await ElectrodomesticoDato.CrearAsync(e);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await ElectrodomesticoDato.BorrarAsync(id);
        }

        public static async Task<bool> ModificarElectrodomestico(int id, Electrodomestico e)
        {
            Validar.Id(id);
            Validar.Texto(e.Nombre, 50, true);
            return await ElectrodomesticoDato.ModificarElectrodomestico(id, e);
        }
    }
}
