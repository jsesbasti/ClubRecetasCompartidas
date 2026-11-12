using DAL.Exceptions;
using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class UnidadDato
    {
        public static async Task<List<Unidad>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Unidad.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Unidad> BuscarIdAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Unidad.FindAsync(id)
                    ?? throw new InvalidOperationException("No se encontró una unidad con ese id");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearAsync(Unidad unidad)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                if (await db.Unidad.AnyAsync(x => x.Nombre == unidad.Nombre))
                    throw new ValorDuplicadoException($"Ya existe una unidad llamada '{unidad.Nombre}'");
                db.Unidad.Add(unidad);
                await db.SaveChangesAsync();
                return unidad.IdUnidad;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe una unidad llamada '{unidad.Nombre}'", ex);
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
                var fila = await db.Unidad.FindAsync(id);
                if (fila is null) return false;
                if (await db.RecetaIngrediente.AnyAsync(x => x.FkUnidad == id))
                    throw new InvalidOperationException("No se puede borrar: hay recetas que usan esta unidad");
                db.Unidad.Remove(fila);
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarAsync(int id, Unidad u)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                var fila = await db.Unidad.FindAsync(id);
                if (fila is null) return false;
                if (await db.Unidad.AnyAsync(x => x.Nombre == u.Nombre && x.IdUnidad != id))
                    throw new ValorDuplicadoException($"Ya existe una unidad llamada '{u.Nombre}'");
                fila.Nombre = u.Nombre;
                await db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe una unidad llamada '{u.Nombre}'", ex);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
