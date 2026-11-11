using Microsoft.EntityFrameworkCore;

namespace DAL.Validators
{
    // Comprueba que los ids a los que se va a apuntar existen, para dar un mensaje claro
    // en vez del error de clave foránea de la BD.
    internal static class Comprobar
    {
        public static async Task Existen(IQueryable<int> idsDeLaTabla, IEnumerable<int> ids, string nombre)
        {
            var buscados = ids.Distinct().ToList();
            if (buscados.Count == 0) return;
            var existentes = await idsDeLaTabla.Where(id => buscados.Contains(id)).ToListAsync();
            var faltan = buscados.Except(existentes).ToList();
            if (faltan.Count > 0)
                throw new InvalidOperationException($"No existe {nombre} con id {string.Join(", ", faltan)}");
        }

        public static Task Existe(IQueryable<int> idsDeLaTabla, int id, string nombre)
            => Existen(idsDeLaTabla, [id], nombre);
    }
}
