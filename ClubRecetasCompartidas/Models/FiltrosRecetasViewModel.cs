#nullable disable
namespace ClubRecetasCompartidas.Models
{
    public class FiltrosRecetasViewModel
    {
        public string Texto { get; set; }
        public bool Favoritos { get; set; }
        public int IdReceta { get; set; }
        public string Ingrediente { get; set; }
        public Boolean EstaAceptada { get; set; }

    }
}
