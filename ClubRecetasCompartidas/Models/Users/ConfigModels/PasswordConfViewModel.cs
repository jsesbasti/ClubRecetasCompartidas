#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users.ConfigModels
{
    public class PasswordConfViewModel
    {
        // se rellena SOLO en la vista
        [Required(ErrorMessage = "Introduce tu contraseña actual")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Introduce una contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string NewPassword { get; set; } = "";

        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [DataType(DataType.Password)]
        [Display(Name = "Repetir nueva contraseña")]
        [Compare("NewPassword", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
