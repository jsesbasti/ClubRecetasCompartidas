using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class TipoComidaDato
    {
        public static async Task<List<TipoComida>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.TipoComida.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<TipoComida> BuscarPorIdAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.TipoComida.FindAsync(id)
                    ?? throw new InvalidOperationException("No se encontró un tipo de comida con ese id");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<TipoComida> BuscarPorNombreAsync(string nombre)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.TipoComida.FirstOrDefaultAsync(x => x.Nombre == nombre)
                    ?? throw new InvalidOperationException("No se encontró un tipo de comida con ese nombre");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearAsync(TipoComida tipo)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                db.TipoComida.Add(tipo);
                await db.SaveChangesAsync();
                return tipo.IdtipoComida;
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
                var tipo = await db.TipoComida.FindAsync(id);
                if (tipo is null) return false;
                if (await db.RecetaTipoComida.AnyAsync(x => x.FkTipoComida == id))
                    throw new InvalidOperationException("No se puede borrar: hay recetas con este tipo de comida");
                db.TipoComida.Remove(tipo);
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task ActualizarAsync(TipoComida tipo)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                db.TipoComida.Update(tipo);
                await db.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ExisteAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.TipoComida.AnyAsync(x => x.IdtipoComida == id);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ExisteNombreAsync(string nombre)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.TipoComida.AnyAsync(x => x.Nombre == nombre);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
