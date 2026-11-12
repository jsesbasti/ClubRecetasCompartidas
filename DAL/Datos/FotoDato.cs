using DAL.Exceptions;
using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class FotoDato
    {
        public static async Task<List<Foto>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Foto.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Foto> BuscarIdAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Foto.FindAsync(id)
                    ?? throw new InvalidOperationException("No se encontró una foto con ese id");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearAsync(Foto foto)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                if (await db.Foto.AnyAsync(x => x.Nombre == foto.Nombre))
                    throw new ValorDuplicadoException($"Ya existe una foto llamada '{foto.Nombre}'");
                db.Foto.Add(foto);
                await db.SaveChangesAsync();
                return foto.IdRecetaFoto;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe una foto llamada '{foto.Nombre}'", ex);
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

        public static async Task<bool> ModificarAsync(int id, Foto u)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                var fila = await db.Foto.FindAsync(id);
                if (fila is null) return false;
                if (await db.Foto.AnyAsync(x => x.Nombre == u.Nombre && x.IdRecetaFoto != id))
                    throw new ValorDuplicadoException($"Ya existe una foto llamada '{u.Nombre}'");
                fila.Nombre = u.Nombre;
                await db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe una foto llamada '{u.Nombre}'", ex);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
