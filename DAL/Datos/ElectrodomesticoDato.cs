using DAL.Exceptions;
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
        public static async Task<int> BuscarNombreAsync(string nombre)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Electrodomestico
                    .Where(x => EF.Functions.Collate(x.Nombre, "Modern_Spanish_CI_AI") == nombre)
                    .Select(x => x.IdElectrodomestico)
                    .FirstOrDefaultAsync();

                // return await  db.Electrodomestico.FirstOrDefaultAsync(x =>
                //    EF.Functions.Collate(x.Nombre, "Modern_Spanish_CI_AI") == nombre)
                //  ?? throw new InvalidOperationException("Electrodoméstico no encontrado");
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
                if (await db.Electrodomestico.AnyAsync(x => x.Nombre == e.Nombre))
                    throw new ValorDuplicadoException($"Ya existe un electrodoméstico llamado '{e.Nombre}'");
                db.Electrodomestico.Add(e);
                await db.SaveChangesAsync();
                return e.IdElectrodomestico;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe un electrodoméstico llamado '{e.Nombre}'", ex);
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
                if (await db.Electrodomestico.AnyAsync(x => x.Nombre == e.Nombre && x.IdElectrodomestico != id))
                    throw new ValorDuplicadoException($"Ya existe un electrodoméstico llamado '{e.Nombre}'");
                electro.Nombre = e.Nombre;
                await db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe un electrodoméstico llamado '{e.Nombre}'", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }
    }
}
