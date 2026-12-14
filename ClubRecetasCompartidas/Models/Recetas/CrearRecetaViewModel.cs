#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Recetas
{
    // Modelo del formulario de receta. Lo usan Crear (IdReceta = 0) y Modificar (IdReceta > 0).
    public class CrearRecetaViewModel
    {
        // 0 = receta nueva. En Modificar identifica la receta; el autor se comprueba siempre con la sesión.
        public int IdReceta { get; set; }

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
        [Display]
        public int NumeroComensales { get; set; }

        [Required(ErrorMessage = "Introduce el tiempo de elaboración, en minutos.")]
        [Range(1, 200, ErrorMessage = "El tiempo de elaboración debe estar entre 1 y 200 minutos.")]
        public int TiempoElaboracion { get; set; }

        [Required(ErrorMessage = "Introduce la descripción de tu receta.")]
        [StringLength(
            15000,
            ErrorMessage = "La elaoración ha de tener un largo de 10 - 15000 caracteres.",
            MinimumLength = 10
        )]
        public string Elaboracion { get; set; }
        public int? FkDificultad { get; set; }

        [MinLength(1, ErrorMessage = "Añade al menos un tipo de comida.")]
        public List<TipoComidaViewModel> TiposComida { get; set; } = new List<TipoComidaViewModel>();

        public List<ElectrodomesticoViewModel> Electrodomesticos { get; set; } = new List<ElectrodomesticoViewModel>();

        public List<IngredienteViewModel> Ingredientes { get; set; } = new List<IngredienteViewModel>();


        public List<IFormFile> FotosSubidas { get; set; }

        // Solo para mostrar la receta al modificarla; no se envían desde el formulario
        public string AutorNombre { get; set; }
        public DateOnly? FechaCreacion { get; set; }
        public string MotivoRechazo { get; set; }
        public List<byte[]> FotosActuales { get; set; } = new List<byte[]>();
    }
}
