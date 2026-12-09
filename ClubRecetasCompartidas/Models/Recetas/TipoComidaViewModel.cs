using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Recetas
{
    public class TipoComidaViewModel
    {
        [Required(ErrorMessage = "Selecciona un tipo de comida.")]
        [Display(Name = "Tipo de comida")]
        public int? FkTipoComida { get; set; }

        // Solo para mostrar la línea en la vista; lo rellena el controlador
        public string? NombreTipoComida { get; set; }
    }
}
