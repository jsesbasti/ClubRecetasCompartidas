using ClubRecetasCompartidas.Dal.Data;
using ClubRecetasCompartidas.Dal.Models;
using ClubRecetasCompartidas.Models.Recetas;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;

namespace ClubRecetasCompartidas.Tools
{
    // Lógica común del formulario de receta: la usan Crear (RecetaController) y Modificar (EditorController).
    // La vista es Views/Shared/_FormRecetaPartial.cshtml y los modales están en Views/Shared/Modales.
    public static class RecetaFormulario
    {
        // Rellena los desplegables del formulario y de los modales (ViewBag.Dificultades, TiposComida,
        // Electrodomesticos, Ingredientes y Unidades).
        public static async Task CargarOpcionesAsync(ClubRecetasCompartidasContext db, ViewDataDictionary viewData)
        {
            var dificultades = await db.Dificultad.AsNoTracking().OrderBy(d => d.IdDificultad).ToListAsync();
            var tiposComida = await db.TipoComida.AsNoTracking().OrderBy(t => t.Nombre).ToListAsync();
            var electrodomesticos = await db.Electrodomestico.AsNoTracking().OrderBy(e => e.Nombre).ToListAsync();
            var ingredientes = await db.Ingrediente.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();
            var unidades = await db.Unidad.AsNoTracking().OrderBy(u => u.Nombre).ToListAsync();

            viewData["Dificultades"] = new SelectList(
                dificultades, nameof(Dificultad.IdDificultad), nameof(Dificultad.Nombre));
            viewData["TiposComida"] = new SelectList(
                tiposComida, nameof(TipoComida.IdtipoComida), nameof(TipoComida.Nombre));
            viewData["Electrodomesticos"] = new SelectList(
                electrodomesticos, nameof(Electrodomestico.IdElectrodomestico), nameof(Electrodomestico.Nombre));
            viewData["Ingredientes"] = new SelectList(
                ingredientes, nameof(Ingrediente.IdIngrediente), nameof(Ingrediente.Nombre));
            viewData["Unidades"] = new SelectList(
                unidades, nameof(Unidad.IdUnidad), nameof(Unidad.Nombre));
        }

        // Rellena los nombres que la vista muestra en las líneas de las listas al pintar el formulario
        public static async Task CompletarNombresAsync(ClubRecetasCompartidasContext db, CrearRecetaViewModel model)
        {
            var nombresIngredientes = await db.Ingrediente.ToDictionaryAsync(i => i.IdIngrediente, i => i.Nombre);
            var nombresUnidades = await db.Unidad.ToDictionaryAsync(u => u.IdUnidad, u => u.Nombre);
            var nombresTiposComida = await db.TipoComida.ToDictionaryAsync(t => t.IdtipoComida, t => t.Nombre);
            var nombresElectrodomesticos = await db.Electrodomestico.ToDictionaryAsync(
                e => e.IdElectrodomestico, e => e.Nombre);

            foreach (var ingrediente in model.Ingredientes)
            {
                ingrediente.NombreIngrediente = nombresIngredientes.GetValueOrDefault(
                    ingrediente.FkIngrediente.GetValueOrDefault()) ?? "";
                ingrediente.NombreUnidad = nombresUnidades.GetValueOrDefault(
                    ingrediente.FkUnidad.GetValueOrDefault()) ?? "";
            }

            foreach (var tipoComida in model.TiposComida)
                tipoComida.NombreTipoComida = nombresTiposComida.GetValueOrDefault(
                    tipoComida.FkTipoComida.GetValueOrDefault()) ?? "";

            foreach (var electrodomestico in model.Electrodomesticos)
                electrodomestico.NombreElectrodomestico = nombresElectrodomesticos.GetValueOrDefault(
                    electrodomestico.FkElectrodomestico.GetValueOrDefault()) ?? "";
        }

        // Comprueba que la dificultad y los ids de las listas existen y que no se repiten.
        // Los errores van al ModelState.
        public static async Task ValidarAsync(
            ClubRecetasCompartidasContext db, CrearRecetaViewModel model, ModelStateDictionary modelState)
        {
            var idsIngredientes = (await db.Ingrediente.Select(i => i.IdIngrediente).ToListAsync()).ToHashSet();
            var idsUnidades = (await db.Unidad.Select(u => u.IdUnidad).ToListAsync()).ToHashSet();
            var idsTiposComida = (await db.TipoComida.Select(t => t.IdtipoComida).ToListAsync()).ToHashSet();
            var idsElectrodomesticos = (
                await db.Electrodomestico.Select(e => e.IdElectrodomestico).ToListAsync()).ToHashSet();

            if (!await db.Dificultad.AnyAsync(d => d.IdDificultad == model.FkDificultad))
                modelState.AddModelError(nameof(model.FkDificultad), "Selecciona una dificultad.");

            for (var i = 0; i < model.Ingredientes.Count; i++)
            {
                var ingrediente = model.Ingredientes[i];

                if (!idsIngredientes.Contains(ingrediente.FkIngrediente.GetValueOrDefault()))
                    modelState.AddModelError($"Ingredientes[{i}].FkIngrediente", "Selecciona un ingrediente válido.");

                if (!idsUnidades.Contains(ingrediente.FkUnidad.GetValueOrDefault()))
                    modelState.AddModelError($"Ingredientes[{i}].FkUnidad", "Selecciona una unidad válida.");
            }

            for (var i = 0; i < model.TiposComida.Count; i++)
            {
                if (!idsTiposComida.Contains(model.TiposComida[i].FkTipoComida.GetValueOrDefault()))
                    modelState.AddModelError($"TiposComida[{i}].FkTipoComida", "Selecciona un tipo de comida válido.");
            }

            for (var i = 0; i < model.Electrodomesticos.Count; i++)
            {
                if (!idsElectrodomesticos.Contains(model.Electrodomesticos[i].FkElectrodomestico.GetValueOrDefault()))
                    modelState.AddModelError(
                        $"Electrodomesticos[{i}].FkElectrodomestico", "Selecciona un electrodoméstico válido.");
            }

            if (model.Ingredientes.GroupBy(i => i.FkIngrediente).Any(g => g.Count() > 1))
                modelState.AddModelError(nameof(model.Ingredientes), "Hay ingredientes repetidos.");

            if (model.TiposComida.GroupBy(t => t.FkTipoComida).Any(g => g.Count() > 1))
                modelState.AddModelError(nameof(model.TiposComida), "Hay tipos de comida repetidos.");

            if (model.Electrodomesticos.GroupBy(e => e.FkElectrodomestico).Any(g => g.Count() > 1))
                modelState.AddModelError(nameof(model.Electrodomesticos), "Hay electrodomésticos repetidos.");
        }
    }
}
