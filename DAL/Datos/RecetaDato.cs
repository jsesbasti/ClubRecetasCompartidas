using DAL.Models;
using DAL.DTOs;
using DAL.Validators;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class RecetaDato
    {
        // Receta con sus electrodomésticos, ingredientes y unidades cargados (para mostrarla)
        private static IQueryable<Receta> ConDetalles(ClubRecetasCompartidasContext db)
            => db.Receta
                .Include(r => r.RecetaElectrodomestico)
                    .ThenInclude(re => re.FkElectrodomesticoNavigation)
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkIngredienteNavigation)
                .Include(r => r.RecetaIngrediente)
                    .ThenInclude(ri => ri.FkUnidadNavigation)
                .Include(r => r.RecetaTipoComida)
                    .ThenInclude(rt => rt.FkTipoComidaNavigation)
                .Include(r => r.FkDificultadNavigation);

        // Comprueba que existen todas las filas a las que apunta la receta (usuario, dificultad, ingredientes...)
        private static async Task ComprobarReferenciasAsync(
            ClubRecetasCompartidasContext db, int? idUsuario, int? idDificultad,
            IEnumerable<LineaIngredienteDto>? ingredientes, IEnumerable<int>? electrodomesticos, IEnumerable<int>? tiposComida)
        {
            if (idUsuario is not null)
                await Comprobar.Existe(db.Usuario.Select(u => u.IdUsuario), idUsuario.Value, "ningún usuario");
            if (idDificultad is not null)
                await Comprobar.Existe(db.Dificultad.Select(d => d.IdDificultad), idDificultad.Value, "ninguna dificultad");
            if (ingredientes is not null)
            {
                await Comprobar.Existen(db.Ingrediente.Select(i => i.IdIngrediente), ingredientes.Select(l => l.IdIngrediente), "ningún ingrediente");
                await Comprobar.Existen(db.Unidad.Select(u => u.IdUnidad), ingredientes.Select(l => l.IdUnidad), "ninguna unidad");
            }
            if (electrodomesticos is not null)
                await Comprobar.Existen(db.Electrodomestico.Select(e => e.IdElectrodomestico), electrodomesticos, "ningún electrodoméstico");
            if (tiposComida is not null)
                await Comprobar.Existen(db.TipoComida.Select(t => t.IdtipoComida), tiposComida, "ningún tipo de comida");
        }

        // Borra las recetas indicadas y todo lo que depende de ellas, sin fiarse de la cascada de la BD.
        // Quien la llame debe abrir la transacción.
        internal static async Task BorrarConDependientesAsync(ClubRecetasCompartidasContext db, List<int> ids)
        {
            if (ids.Count == 0) return;
            await db.RecetaIngrediente.Where(x => ids.Contains(x.FkReceta)).ExecuteDeleteAsync();
            await db.RecetaElectrodomestico.Where(x => ids.Contains(x.FkReceta)).ExecuteDeleteAsync();
            await db.RecetaTipoComida.Where(x => ids.Contains(x.FkReceta)).ExecuteDeleteAsync();
            await db.Foto.Where(x => ids.Contains(x.FkReceta)).ExecuteDeleteAsync();
            await db.UsuarioFavorito.Where(x => ids.Contains(x.FkReceta)).ExecuteDeleteAsync();
            await db.Receta.Where(r => ids.Contains(r.IdReceta)).ExecuteDeleteAsync();
        }

        public static async Task<int> CrearAsync(Receta r)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                await ComprobarReferenciasAsync(db, r.FkUsuario, r.FkDificultad,
                    r.RecetaIngrediente.Select(ri => new LineaIngredienteDto(ri.FkIngrediente, ri.FkUnidad, ri.Cantidad)),
                    r.RecetaElectrodomestico.Select(re => re.FkElectrodomestico),
                    r.RecetaTipoComida.Select(rt => rt.FkTipoComida));

                db.Receta.Add(r);
                await db.SaveChangesAsync();
                return r.IdReceta;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<List<Receta>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var filas = await ConDetalles(db).ToListAsync();
                return filas;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Receta> BuscarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var receta = await ConDetalles(db).FirstOrDefaultAsync(r => r.IdReceta == id);
                return receta ?? throw new InvalidOperationException("Receta no encontrada");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> BorrarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                if (!await db.Receta.AnyAsync(r => r.IdReceta == id)) return false;

                // Todo en una transacción: o se borra todo o no se borra nada.
                await using var tx = await db.Database.BeginTransactionAsync();
                await BorrarConDependientesAsync(db, [id]);
                await tx.CommitAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarAsync(int idReceta, ModificarRecetaDto dto)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var receta = await db.Receta.FirstOrDefaultAsync(r => r.IdReceta == idReceta);
                if (receta is null) return false;

                await ComprobarReferenciasAsync(db, null, dto.FkDificultad,
                    dto.Ingredientes, dto.Electrodomesticos, dto.TiposComida);

                if (dto.Nombre is not null)            receta.Nombre = dto.Nombre;
                if (dto.EstaAceptada is not null)      receta.EstaAceptada = dto.EstaAceptada.Value;
                if (dto.NumeroComensales is not null)  receta.NumeroComensales = dto.NumeroComensales.Value;
                if (dto.TiempoElaboracion is not null) receta.TiempoElaboracion = dto.TiempoElaboracion.Value;
                if (dto.Elaboracion is not null)       receta.Elaboracion = dto.Elaboracion;
                if (dto.FkDificultad is not null)      receta.FkDificultad = dto.FkDificultad.Value;

                if (dto.Ingredientes is not null)
                {
                    await db.Entry(receta).Collection(r => r.RecetaIngrediente).LoadAsync();
                    SincronizarIngredientes(db, receta, dto.Ingredientes);
                }

                if (dto.Electrodomesticos is not null)
                {
                    await db.Entry(receta).Collection(r => r.RecetaElectrodomestico).LoadAsync();
                    SincronizarElectrodomesticos(db, receta, dto.Electrodomesticos);
                }

                if (dto.TiposComida is not null)
                {
                    await db.Entry(receta).Collection(r => r.RecetaTipoComida).LoadAsync();
                    SincronizarTiposComida(db, receta, dto.TiposComida);
                }

                await db.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        private static void SincronizarIngredientes(
            ClubRecetasCompartidasContext db, Receta receta, List<LineaIngredienteDto> nuevas
            )
        {
            var sobran = receta.RecetaIngrediente
                .Where(ri => !nuevas.Any(n => n.IdIngrediente == ri.FkIngrediente))
                .ToList();
            db.RecetaIngrediente.RemoveRange(sobran);

            foreach (var n in nuevas)
            {
                var existente = receta.RecetaIngrediente
                    .FirstOrDefault(ri => ri.FkIngrediente == n.IdIngrediente);
                if (existente is null)
                {
                    receta.RecetaIngrediente.Add(new RecetaIngrediente
                    {
                        FkIngrediente = n.IdIngrediente,
                        FkUnidad = n.IdUnidad,
                        Cantidad = n.Cantidad
                    });
                }
                else
                {
                    existente.FkUnidad = n.IdUnidad;
                    existente.Cantidad = n.Cantidad;
                }
            }
        }

        private static void SincronizarElectrodomesticos(ClubRecetasCompartidasContext db, Receta receta, List<int> ids)
        {
            var sobran = receta.RecetaElectrodomestico
                .Where(re => !ids.Contains(re.FkElectrodomestico))
                .ToList();
            db.RecetaElectrodomestico.RemoveRange(sobran);

            var actuales = receta.RecetaElectrodomestico
                .Select(re => re.FkElectrodomestico)
                .ToHashSet();
            foreach (var id in ids.Where(id => !actuales.Contains(id)))
                receta.RecetaElectrodomestico.Add(new RecetaElectrodomestico { FkElectrodomestico = id });
        }

        private static void SincronizarTiposComida(ClubRecetasCompartidasContext db, Receta receta, List<int> ids)
        {
            var sobran = receta.RecetaTipoComida
                .Where(rt => !ids.Contains(rt.FkTipoComida))
                .ToList();
            db.RecetaTipoComida.RemoveRange(sobran);

            var actuales = receta.RecetaTipoComida
                .Select(rt => rt.FkTipoComida)
                .ToHashSet();
            foreach (var id in ids.Where(id => !actuales.Contains(id)))
                receta.RecetaTipoComida.Add(new RecetaTipoComida { FkTipoComida = id });
        }
    }
}
