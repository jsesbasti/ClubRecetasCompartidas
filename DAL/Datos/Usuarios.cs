using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class Usuarios
    {
        public static async Task<int> CrearAsync(Usuario u)
        {
            try
            {
                using var db = ConexionEf.CrearContexto();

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
                using var db = ConexionEf.CrearContexto();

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
                using var db = ConexionEf.CrearContexto();

                var user = await db.Usuario
                    .Where(u => u.IdUsuario == id)
                    .FirstOrDefaultAsync();
                return user ?? throw new InvalidOperationException("Usuario no encontrado");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
