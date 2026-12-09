using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Recetas
{
    public class ElectrodomesticoViewModel
    {
        [Required(ErrorMessage = "Selecciona un electrodoméstico.")]
        [Display(Name = "Electrodoméstico")]
        public int? FkElectrodomestico { get; set; }

        // Solo para mostrar la línea en la vista; lo rellena el controlador
        public string? NombreElectrodomestico { get; set; }
    }
}
