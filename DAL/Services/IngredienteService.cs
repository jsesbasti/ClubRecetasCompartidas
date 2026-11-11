using DAL.Datos;
using DAL.Models;
using DAL.Validators;

namespace DAL.Services
{
    public static class IngredienteService
    {
        public static void Mostrar(Ingrediente i)
            => Console.WriteLine($"{i.IdIngrediente} => {i.Nombre}");

        public static async Task<List<Ingrediente>> ListarAsync()
            => await IngredienteDato.ListarAsync();

        public static async Task<Ingrediente> BuscarAsync(int id)
        {
            Validar.Id(id);
            return await IngredienteDato.BuscarAsync(id);
        }

        public static async Task<int> CrearAsync(Ingrediente e)
        {
            Validar.Texto(e.Nombre, 50, true);
            return await IngredienteDato.CrearAsync(e);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await IngredienteDato.BorrarAsync(id);
        }

        public static async Task<bool> ModificarIngrediente(int id, Ingrediente e)
        {
            Validar.Id(id);
            Validar.Texto(e.Nombre, 50, true);
            return await IngredienteDato.ModificarIngrediente(id, e);
        }
    }
}
