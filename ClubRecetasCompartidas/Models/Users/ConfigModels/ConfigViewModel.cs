#nullable disable
using ClubRecetasCompartidas;
using System.ComponentModel.DataAnnotations;

namespace ClubRecetasCompartidas.Models.Users.ConfigModels
{
    public class ConfigViewModel
    {
        public int IdUsuario { get; set; }

        public PasswordConfViewModel PasswdConf { get; set; }
        public EmailConfViewModel EmailConf { get; set; }
        public UserConfigViewModel UserConf { get; set; }
        public DeleteAccountViewModel DeleteConf { get; set; }
    }
}
