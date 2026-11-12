using DAL.Exceptions;
using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class PaisDato
    {
        public static async Task<List<Pais>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Pais.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
        public static async Task<Pais> BuscarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Pais.FindAsync(id)
                    ?? throw new InvalidOperationException("Pais no encontrado");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
        public static async Task<int> CrearAsync(Pais p)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                if (await db.Pais.AnyAsync(x => x.Nombre == p.Nombre))
                    throw new ValorDuplicadoException($"Ya existe un pais llamado '{p.Nombre}'");
                db.Pais.Add(p);
                await db.SaveChangesAsync();
                return p.IdPais;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe un pais llamado '{p.Nombre}'", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.InnerException?.Message);
                throw;
            }
        }
        public static async Task<int> ActualizarAsync(Pais p)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                if (!await db.Pais.AnyAsync(x => x.IdPais == p.IdPais))
                    throw new InvalidOperationException("Pais no encontrado");
                if (await db.Pais.AnyAsync(x => x.Nombre == p.Nombre && x.IdPais != p.IdPais))
                    throw new ValorDuplicadoException($"Ya existe un pais llamado '{p.Nombre}'");
                db.Pais.Update(p);
                return await db.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe un pais llamado '{p.Nombre}'", ex);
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
                var pais = await db.Pais.FindAsync(id);
                if (pais == null)
                    throw new InvalidOperationException("Pais no encontrado");
                db.Pais.Remove(pais);
                return await db.SaveChangesAsync() > 0;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
        public static async Task<Pais> BuscarNombreAsync(string nombre)
        {
            try
            { 
                await using var db = ConexionEf.CrearContexto();
                return await db.Pais.FirstOrDefaultAsync(x =>
                    EF.Functions.Collate(x.Nombre, "Modern_Spanish_CI_AI") == nombre)
                    ?? throw new InvalidOperationException("Pais no encontrado");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
