using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class Recetas
    {
        public static async Task<int> CrearAsync(Receta r)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                db.Receta.Add(r);
                await db.SaveChangesAsync();
                return r.IdReceta;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<List<Receta>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var filas = db.Receta.ToList();
                return filas;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var fila = await db.Receta
                    .SingleOrDefaultAsync(r => r.IdReceta == id);
                if (fila is null) return false;
                db.Receta.Remove(fila);
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarElaboracionAsync(int id, string elaboracion)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var fila = await db.Receta.SingleOrDefaultAsync(r => r.IdReceta == id);
                if (fila is null) return false;
                fila.Elaboracion = elaboracion;
                fila.EstaAceptada = false;
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
        
        public static async Task<bool> ModificarNombreAsync(int id, string nombre)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var fila = await db.Receta.SingleOrDefaultAsync(r => r.IdReceta == id);
                if (fila is null) return false;
                fila.Nombre = nombre;
                fila.EstaAceptada = false;
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
        
        public static async Task<bool> ModificarAsync(int id, string nombre)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var fila = await db.Receta.SingleOrDefaultAsync(r => r.IdReceta == id);
                if (fila is null) return false;
                fila.Nombre = nombre;
                fila.EstaAceptada = false;
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
