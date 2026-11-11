using DAL.Models;
using DAL.DTOs;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class RecetaDato
    {
        public static async Task<int> CrearAsync(Receta r)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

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

                var filas = db.Receta.ToList();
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

                var receta = await db.Receta.FindAsync(id);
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

                var receta = await db.Receta.FindAsync(id);
                if (receta is null) return false;
                db.Receta.Remove(receta);
                await db.SaveChangesAsync();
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
            await using var db = ConexionEf.CrearContexto();

            var receta = await db.Receta.FirstOrDefaultAsync(r => r.IdReceta == idReceta);
            if (receta is null) return false;
            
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
