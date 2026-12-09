using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Recetas
{
    public class IngredienteViewModel
    {
        [Required(ErrorMessage = "Selecciona un ingrediente.")]
        [Display(Name = "Ingrediente")]
        public int? FkIngrediente { get; set; }

        [Required(ErrorMessage = "Introduce una cantidad.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Introduce una cantidad mayor que cero.")]
        [Display(Name = "Cantidad")]
        public double? CantidadIngrediente { get; set; }

        [Required(ErrorMessage = "Selecciona una unidad.")]
        [Display(Name = "Unidad")]
        public int? FkUnidad { get; set; }

        // Solo para mostrar la línea en la vista; los rellena el controlador
        public string? NombreIngrediente { get; set; }
        public string? NombreUnidad { get; set; }
    }
}
