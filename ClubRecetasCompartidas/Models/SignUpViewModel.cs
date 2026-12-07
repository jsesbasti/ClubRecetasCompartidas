#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "Introduce un NickName.")]
        [StringLength(
            100,
            ErrorMessage = "The {0} must be at least {2} and at most {1} characters long.",
            MinimumLength = 2
        )]
        public string NickName { get; set; }

        [Required(ErrorMessage = "Introduce una contraseña.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Introduce un correo electrónico.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Dirección de correo electrónico no válida.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Introduce un país.")]
        [DataType(DataType.Text)]
        [Display(Name = "País")]
        public string Pais { get; set; }
    }
}
