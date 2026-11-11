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
            Console.WriteLine($"-------RECETA {r.IdReceta}-------");
            Console.WriteLine($"Nombre de la receta: {r.Nombre}");
            Console.WriteLine($"Estado: {(r.EstaAceptada ? "Publicada" : "Pendiente de aprobar")}");
            Console.WriteLine($"Numero de comensales {r.NumeroComensales}");
            Console.WriteLine($"Tiempo de elaboración: {r.TiempoElaboracion}min");
            Console.WriteLine($"Elaboración: {r.Elaboracion}");
            Console.WriteLine($"Fecha de creación: {r.FechaCreacion}");
            var electros = r.RecetaElectrodomestico
                .Select(re => re.FkElectrodomesticoNavigation.Nombre);
            Console.WriteLine($"Electrodomésticos: {string.Join(", ", electros)}");
            var ingredientes = r.RecetaIngrediente
                .Select(ri => $"{ri.FkIngredienteNavigation.Nombre} ({ri.Cantidad} {ri.FkUnidadNavigation.Nombre})");
            Console.WriteLine($"Ingredientes: {string.Join(", ", ingredientes)}");
        }

        public static async Task<List<Receta>> ListarAsync()
            => await RecetaDato.ListarAsync();

        public static async Task<Receta> BuscarAsync(int id)
        {
            Validar.Id(id);
            return await RecetaDato.BuscarAsync(id);
        }

        public static async Task<bool> ModificarAsync(int id, ModificarRecetaDto dto)
        {
            Validar.Id(id);
            if (dto.Nombre is not null) Validar.Texto(dto.Nombre, 50, true);
            if (dto.FkDificultad is not null) Validar.Id(dto.FkDificultad.Value);
            if (dto.Ingredientes is not null) Validar.LineasIngrediente(dto.Ingredientes);
            return await RecetaDato.ModificarAsync(id, dto);
        }

        public static async Task<int> CrearAsync(Receta r)
        {
            //Validar datos receta
            Validar.LineasIngrediente(r.RecetaIngrediente
                .Select(ri => new LineaIngredienteDto(ri.FkIngrediente, ri.FkUnidad, ri.Cantidad)));
            return await RecetaDato.CrearAsync(r);
        }
    }
}
