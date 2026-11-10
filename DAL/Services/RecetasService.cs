using DAL.Datos;
using DAL.Models;
namespace DAL.Services
{
    public static class RecetasService
    {
        public static void Mostrar(Receta r)
        {
            Console.WriteLine(r.Nombre);
            Console.WriteLine(r.EstaAceptada ? "Publicada" : "Pendiente de aprobar");
            Console.WriteLine(r.NumeroComensales);
            Console.WriteLine(r.Elaboracion);
            Console.WriteLine(r.FechaCreacion);
        }

        public static async Task<List<Receta>> ListarAsync()
            => await Recetas.ListarAsync();
    }
}
