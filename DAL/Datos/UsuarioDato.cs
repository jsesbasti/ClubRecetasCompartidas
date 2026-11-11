using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class UsuarioDato
    {
        public static async Task<int> CrearAsync(Usuario u)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                db.Usuario.Add(u);
                await db.SaveChangesAsync();
                return u.IdUsuario;
            } catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<List<Usuario>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var filas = db.Usuario.ToList();
                return (filas);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Usuario> BuscarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var user = await db.Usuario
                    .SingleOrDefaultAsync(u => u.IdUsuario == id);
                return user ?? throw new InvalidOperationException("Usuario no encontrado");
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

                var fila = await db.Usuario
                    .SingleOrDefaultAsync(u => u.IdUsuario == id);
                if (fila is null) return false;
                if (db.Usuario.Where(u => u.FkTipoUsuario == 1).ToList().Count == 1)
                    throw new InvalidOperationException("No se puede eliminar el ultimo administrador");
                db.Usuario.Remove(fila);
                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarAsync()
        {
            throw new NotImplementedException();
        }
    }
}
