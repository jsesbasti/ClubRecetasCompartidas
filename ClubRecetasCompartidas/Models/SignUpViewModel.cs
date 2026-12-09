#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "Introduce un nombre.")]
        [StringLength(
            50,
            ErrorMessage = "El nombre si lo pones debe tener un mínimo de 2 letras, hasta 50.",
            MinimumLength = 2
        )]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Introduce un apellido.")]
        [StringLength(
            50,
            ErrorMessage = "El apellido si lo pones debe tener un mínimo de 2 letras, hasta 50.",
            MinimumLength = 2
        )]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "Introduce tu fecha de nacimiento en formato dd/mm/yyyy.")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; }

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
