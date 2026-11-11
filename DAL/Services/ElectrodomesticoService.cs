using DAL.Datos;
using DAL.Models;
using DAL.Validators;
using static System.Net.Mime.MediaTypeNames;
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
            Validar.Texto(e.Nombre, 50, true);
            return await ElectrodomesticoDato.CrearAsync(e);
        }

        public static async Task BorrarAsync(int id)
        {
            Validar.Id(id);
            await ElectrodomesticoDato.BorrarAsync(id);
        }   

        public static async Task ModificarElectrodomestico(int id, Electrodomestico e)
        {
            Validar.Id(id);
            Validar.Texto(e.Nombre, 50, true);
            await ElectrodomesticoDato.ModificarElectrodomestico(id, e);
        }   
    }
}
