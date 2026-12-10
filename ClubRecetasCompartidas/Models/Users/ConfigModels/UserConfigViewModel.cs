#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users.ConfigModels
{
    public class UserConfigViewModel
    {
        [Display(Name = "Usuario")]
        [Required(ErrorMessage = "Introduce un nombre de usuario de al menos 6 caracteres")]
        [MinLength(6)]
        public string Username { get; set; }

        // se rellena SOLO en la vista
        [Required(ErrorMessage = "Introduce tu contraseña actual")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string Password { get; set; } = "";
    }
}
