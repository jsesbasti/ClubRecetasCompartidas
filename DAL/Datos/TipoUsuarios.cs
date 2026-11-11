using DAL.Models;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class TipoUsuarios
    {
        public static async Task<int> BuscarNombre(string name)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var id = await db.TipoUsuario
                    .Where(p => p.Nombre.StartsWith(name))
                    .Select(p => (int?)p.IdTipoUsuario)
                    .FirstOrDefaultAsync();

                if (id == null)
                    throw new InvalidOperationException(
                        "No se ha encontrado ningún tipo de usuario que coincida con la busqueda");
                return id.Value;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearAsync(TipoUsuario tu)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                await db.TipoUsuario.AddAsync(tu);
                return tu.IdTipoUsuario;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
