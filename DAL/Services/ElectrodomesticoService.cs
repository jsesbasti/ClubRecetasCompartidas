using DAL.Models;
using DAL.Datos;
namespace DAL.Services
{
    public static class ElectrodomesticoService
    {
        public static void Mostrar(Electrodomestico r)
        {
            Console.WriteLine(r.IdElectrodomestico);
            Console.WriteLine(r.Nombre);
        }
        
        public static async Task<List<Electrodomestico>> ListarAsync()
            => await ElectrodomesticoDato.ListarAsync();

        public static async Task<int> CrearAsync(Electrodomestico e)
        {
            // ValidarElectrodomestico(e);
            return await ElectrodomesticoDato.CrearAsync(e);
        }

        public static async Task BorrarAsync(int id)
        {
            await ElectrodomesticoDato.BorrarAsync(id);
        }   

        public static async Task ModificarElectrodomestico(int id, Electrodomestico e)
        {
            await ElectrodomesticoDato.ModificarElectrodomestico(id, e);
        }   
    }
}
