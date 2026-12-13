#nullable disable
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users
{
    public class OlvidePasswordViewModel
    {
        [Required(ErrorMessage = "Introduce tu usuario.")]
        [StringLength(20, ErrorMessage = "El usuario no puede superar los 20 caracteres.")]
        [Display(Name = "Usuario (NickName)")]
        public string NickName { get; set; }
    }
}
