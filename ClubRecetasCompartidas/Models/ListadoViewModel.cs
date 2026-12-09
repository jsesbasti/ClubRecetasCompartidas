#nullable disable
namespace ClubRecetasCompartidas.Models
{
    public class ListadoViewModel
    {
        public List<TarjetaRecetaViewModel> listaTarjetas { get; set; } = new();
        public FiltrosRecetasViewModel filtros { get; set; }
    }
}
