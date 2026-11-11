using DAL.Models;
using System.Diagnostics;

namespace DAL.Datos
{
    public static class DificultadDato
    {
        public static async Task<List<Dificultad>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                var filas = db.Dificultad.ToList();
                return filas;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
