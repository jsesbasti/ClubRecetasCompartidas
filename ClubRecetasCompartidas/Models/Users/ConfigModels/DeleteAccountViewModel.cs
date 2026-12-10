#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users.ConfigModels
{
    public class DeleteAccountViewModel
    {
        // se rellena SOLO en la vista
        [Required(ErrorMessage = "Introduce tu contraseña para confirmar")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string Password { get; set; } = "";
    }
}
