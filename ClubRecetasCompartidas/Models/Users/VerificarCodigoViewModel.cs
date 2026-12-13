#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users
{
    // Formulario para introducir un código recibido por email
    // (verificar el email o confirmar un cambio de email).
    public class VerificarCodigoViewModel
    {
        [Required(ErrorMessage = "Introduce el código que te hemos enviado.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "El código tiene 6 dígitos.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; }
    }
}
