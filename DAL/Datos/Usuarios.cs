using DAL.Models;
using System.Diagnostics;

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
            using var db = ConexionEf.CrearContexto();

            var filas = db.Usuario.ToList();
            return (filas);
        }
    }
}
