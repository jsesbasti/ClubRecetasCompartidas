using DAL.Datos;
using DAL.DTOs;
using DAL.Models;
using DAL.Validators;

namespace DAL.Services
{
    public static class RecetaService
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
            => await RecetaDato.ListarAsync();

        public static async Task<bool> ModificarAsync(int id, ModificarRecetaDto dto)
        {
            Validar.Id(id);
            if (dto.Nombre is not null) Validar.Texto(dto.Nombre, 50, true);
            if (dto.FkDificultad is not null) Validar.Id(dto.FkDificultad.Value);
            return await RecetaDato.ModificarAsync(id, dto);
        }
    }
}
