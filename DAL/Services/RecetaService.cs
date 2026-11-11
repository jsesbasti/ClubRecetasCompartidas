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
            Console.WriteLine($"Dificultad: {r.FkDificultadNavigation?.Nombre}");
            Console.WriteLine($"Numero de comensales {r.NumeroComensales}");
            Console.WriteLine($"Tiempo de elaboración: {r.TiempoElaboracion}min");
            Console.WriteLine($"Elaboración: {r.Elaboracion}");
            Console.WriteLine($"Fecha de creación: {r.FechaCreacion:dd/MM/yyyy}");
            var tipos = r.RecetaTipoComida
                .Select(rt => rt.FkTipoComidaNavigation.Nombre.Trim());
            Console.WriteLine($"Tipos de comida: {string.Join(", ", tipos)}");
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
            if (dto.Nombre is not null)            Validar.Texto(dto.Nombre, 200, true);
            if (dto.Elaboracion is not null)       Validar.Texto(dto.Elaboracion, int.MaxValue, true);
            if (dto.NumeroComensales is not null)  Validar.Positivo(dto.NumeroComensales.Value, "El número de comensales");
            if (dto.TiempoElaboracion is not null) Validar.Positivo(dto.TiempoElaboracion.Value, "El tiempo de elaboración");
            if (dto.FkDificultad is not null)      Validar.Id(dto.FkDificultad.Value);
            if (dto.Ingredientes is not null)      Validar.LineasIngrediente(dto.Ingredientes);
            if (dto.Electrodomesticos is not null) Validar.Ids(dto.Electrodomesticos, "electrodoméstico");
            if (dto.TiposComida is not null)       Validar.Ids(dto.TiposComida, "tipo de comida");
            return await RecetaDato.ModificarAsync(id, dto);
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await RecetaDato.BorrarAsync(id);
        }

        public static async Task<int> CrearAsync(Receta r)
        {
            Validar.Texto(r.Nombre, 200, true);
            Validar.Texto(r.Elaboracion, int.MaxValue, true);
            Validar.Positivo(r.NumeroComensales, "El número de comensales");
            Validar.Positivo(r.TiempoElaboracion, "El tiempo de elaboración");
            Validar.Id(r.FkDificultad);
            if (r.FkUsuario is not null) Validar.Id(r.FkUsuario.Value);
            Validar.LineasIngrediente(r.RecetaIngrediente
                .Select(ri => new LineaIngredienteDto(ri.FkIngrediente, ri.FkUnidad, ri.Cantidad)));
            Validar.Ids(r.RecetaElectrodomestico.Select(re => re.FkElectrodomestico), "electrodoméstico");
            Validar.Ids(r.RecetaTipoComida.Select(rt => rt.FkTipoComida), "tipo de comida");
            return await RecetaDato.CrearAsync(r);
        }
    }
}
