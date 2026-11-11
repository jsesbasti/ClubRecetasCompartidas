using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Datos
{
    public static class IngredienteDato
    {
        public static async Task<List<Ingrediente>> ListarAsync()
        {
            using var db = ConexionEf.CrearContexto();
            var filas = db.Ingrediente.ToList();
            return filas;
        }
        
        public static async Task<int> CrearAsync(Ingrediente e)
        {
            using var db = ConexionEf.CrearContexto();
            db.Ingrediente.Add(e);
            await db.SaveChangesAsync();
            return e.IdIngrediente;
        }
        
        public static async Task BorrarAsync(int id)
        {
            using var db = ConexionEf.CrearContexto();
            var ingrediente = await db.Ingrediente.FindAsync(id);
            if (ingrediente != null)
            {
                db.Ingrediente.Remove(ingrediente);
                await db.SaveChangesAsync();
            }
        }

        public static async Task ModificarIngrediente(int id, Ingrediente e)
        {
            using var db = ConexionEf.CrearContexto();
            var ingrediente = await db.Ingrediente.FindAsync(id);
            if (ingrediente != null)
            {
                ingrediente.Nombre = e.Nombre;
                await db.SaveChangesAsync();
            }
        }
    }
}
