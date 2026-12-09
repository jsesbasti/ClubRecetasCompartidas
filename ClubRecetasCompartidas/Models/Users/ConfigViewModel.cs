#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users
{
    public class ConfigViewModel
    {
        public int IdUsuario { get; set; }

        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [MinLength(6)]
        public string Username { get; set; }


        // Para cambio de contraseña se rellena SOLO en la vista
        [Required(ErrorMessage = "Introduce tu contraseña actual")]
        [Display(Name = "Contraseña actual")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Introduce una contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [DataType(DataType.Password)]
        [Display(Name = "Repetir nueva contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; }
    }
}
