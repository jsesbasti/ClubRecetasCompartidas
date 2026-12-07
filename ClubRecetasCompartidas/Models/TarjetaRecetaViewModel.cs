using ClubRecetasCompartidas.Dal.Models;

namespace ClubRecetasCompartidas.Models
{
    public class TarjetaRecetaViewModel
    {
        public int IdReceta { get; set; }

        public string Nombre { get; set; }

        public int TiempoElaboracion { get; set; }

        public int FkUsuario { get; set; }

        public string NombreDificultad { get; set; }
        public bool EsFavorita { get; set; }

       // necesito solo la primera foto de la receta, no todas, para mostrarla en la tarjeta de la receta
       //no se como ponerlo
        public virtual ICollection<Foto> Foto { get; set; } = new List<Foto>();

        public virtual ICollection<RecetaTipoComida> RecetaTipoComida { get; set; } = new List<RecetaTipoComida>();

        public static TarjetaRecetaViewModel FromReceta(Receta a) => new()
        {
            IdReceta = a.IdReceta,
            Nombre = a.Nombre,
            TiempoElaboracion = a.TiempoElaboracion,
            FkUsuario = a.FkUsuario,
            NombreDificultad = a.FkDificultadNavigation.Nombre,
            EsFavorita = a.UsuarioFavorito.Any()
        };
    }
}

