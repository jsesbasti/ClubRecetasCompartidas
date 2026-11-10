using DAL.Models;
using System.Security.Cryptography.Pkcs;

namespace DAL.Datos
{
    public static class Recetas
    {
        public static async Task<int> CrearAsync(Receta r)
        {
            using var db = ConexionEf.CrearContexto();

            db.Receta.Add(r);
            await db.SaveChangesAsync();
            return r.IdReceta;
        }

        public static async Task<List<Receta>> ListarAsync()
        {
            using var db = ConexionEf.CrearContexto();

            var filas = db.Receta.ToList();
            return filas;
        }
    }
}
