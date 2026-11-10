using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class TipoUsuarios
    {
        public static async Task<int> BuscarNombre(string name)
        {
            using var db = ConexionEf.CrearContexto();

            var id = await db.TipoUsuario
                .Where(p => p.Nombre.StartsWith(name))
                .Select(p => (int?)p.IdTipoUsuario)
                .FirstOrDefaultAsync();

            if (id == null)
                throw new InvalidOperationException("No se ha encontrado ningún tipo de usuario que coincida con la busqueda");
            return id.Value;
        }
    }
}
