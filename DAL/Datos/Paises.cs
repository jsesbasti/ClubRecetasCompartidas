using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class Paises
    {
        public static async Task<int> BuscarNombre(string name)
        {
            await using var db = ConexionEf.CrearContexto();

            var id = await db.Pais
                .Where(p => p.Nombre.StartsWith(name))
                .Select(p => (int?)p.IdPais)
                .FirstOrDefaultAsync();

            if (id == null)
                throw new InvalidOperationException("No se ha encontrado ningún pais que coincida con la busqueda");
            return id.Value;
        }
    }
}
