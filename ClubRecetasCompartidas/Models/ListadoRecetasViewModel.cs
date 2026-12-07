#nullable disable
using ClubRecetasCompartidas;
using ClubRecetasCompartidas.Dal.Models;

namespace ClubRecetasCompartidas.Models
{
    public class ListadoRecetasViewModel
    {
        List<Receta> ListadoRecetas { get; set; }
        List<TipoUsuario> TiposUsuarios { get; set; }
        FiltrosRecetasViewModel Filtros { get; set; }
        string      Username { get; set; }
        int         TipoUsuario { get; set; }
    }
}
