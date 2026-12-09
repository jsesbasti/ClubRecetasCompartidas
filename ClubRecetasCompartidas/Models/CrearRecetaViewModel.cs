using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models
{
    public class CrearRecetaViewModel
    {
        [Required(ErrorMessage = "Introduce el nombre de tu receta.")]
        [StringLength(
            200,
            ErrorMessage = "No puedes poner más de 200 caracteres.",
            MinimumLength = 2
        )]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Pendiente aceptación.")]
        public bool EstaAceptada { get; set; }

        [Required(ErrorMessage = "Introduce el número de comensales.")]
        [Range(1, 10, ErrorMessage = "El número de comensales debe estar entre 1 y 10.")]
        public int NumeroComensales { get; set; }

        [Required(ErrorMessage = "Introduce el tiempo de elaboración, en minutos.")]
        [Range(1, 200, ErrorMessage = "El tiempo de elaboración debe estar entre 1 y 200 minutos.")]
        public int TiempoElaboracion { get; set; }

        [Required(ErrorMessage = "Introduce la descripción de tu receta.")]
        [StringLength(
            500,
            ErrorMessage = "No puedes poner más de 500 caracteres.",
            MinimumLength = 10
        )]
        public string Elaboracion { get; set; }
        public int? FkDificultad { get; set; }
        public int? FkTipoComida { get; set; }
        public int? FkElectrodomestico { get; set; }
        public int? FkIngrediente { get; set; }
        public double? CantidadIngrediente { get; set; }
        public int? FkUnidad { get; set; }
    }
}
