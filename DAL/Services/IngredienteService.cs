using DAL.Datos;
using DAL.Models;
using DAL.Validators;
using static System.Net.Mime.MediaTypeNames;
namespace DAL.Services

{
    public static class IngredienteService
    {
         public static void Mostrar(Ingrediente r)
        {
            Console.WriteLine(r.IdIngrediente);
            Console.WriteLine(r.Nombre);
        }
        
        public static async Task<List<Ingrediente>> ListarAsync()
            => await IngredienteDato.ListarAsync();
        
        public static async Task<int> CrearAsync(Ingrediente e)
        {
            Validar.Texto(e.Nombre, 50, true);
            return await IngredienteDato.CrearAsync(e);
        }

        public static async Task BorrarAsync(int id)
        {
            Validar.Id(id);
            await IngredienteDato.BorrarAsync(id);
        }

        public static async Task ModificarIngrediente(int id, Ingrediente e)
        {
            Validar.Id(id);
            Validar.Texto(e.Nombre, 50, true);
            await IngredienteDato.ModificarIngrediente(id, e);
        }   
    }
}
