using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class IngredienteDato
    {
        public static async Task<List<Ingrediente>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Ingrediente.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Ingrediente> BuscarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Ingrediente.FindAsync(id)
                    ?? throw new InvalidOperationException("Ingrediente no encontrado");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearAsync(Ingrediente e)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                db.Ingrediente.Add(e);
                await db.SaveChangesAsync();
                return e.IdIngrediente;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                var ingrediente = await db.Ingrediente.FindAsync(id);
                if (ingrediente is null) return false;
                if (await db.RecetaIngrediente.AnyAsync(x => x.FkIngrediente == id))
                    throw new InvalidOperationException("No se puede borrar: hay recetas que usan este ingrediente");
                db.Ingrediente.Remove(ingrediente);
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarIngrediente(int id, Ingrediente e)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                var ingrediente = await db.Ingrediente.FindAsync(id);
                if (ingrediente is null) return false;
                ingrediente.Nombre = e.Nombre;
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }
    }
}
