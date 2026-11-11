using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class ElectrodomesticoDato
    {
        public static async Task<List<Electrodomestico>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Electrodomestico.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Electrodomestico> BuscarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Electrodomestico.FindAsync(id)
                    ?? throw new InvalidOperationException("Electrodoméstico no encontrado");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearAsync(Electrodomestico e)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                db.Electrodomestico.Add(e);
                await db.SaveChangesAsync();
                return e.IdElectrodomestico;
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
                var electro = await db.Electrodomestico.FindAsync(id);
                if (electro is null) return false;
                if (await db.RecetaElectrodomestico.AnyAsync(x => x.FkElectrodomestico == id))
                    throw new InvalidOperationException("No se puede borrar: hay recetas que usan este electrodoméstico");
                db.Electrodomestico.Remove(electro);
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarElectrodomestico(int id, Electrodomestico e)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                var electro = await db.Electrodomestico.FindAsync(id);
                if (electro is null) return false;
                electro.Nombre = e.Nombre;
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
