using DAL.Datos;
using DAL.Models;

namespace DAL.Services
{
    public static class DificultadService
    {
        public static void Mostrar(Dificultad d)
            => Console.WriteLine($"{d.IdDificultad} => {d.Nombre}");

        public static async Task<List<Dificultad>> ListarAsync()
            => await DificultadDato.ListarAsync();
    }
}
