#nullable disable
using ClubRecetasCompartidas.Dal.Models;

namespace ClubRecetasCompartidas.Models
{
    public class TarjetaRecetaViewModel
    {
<<<<<<<< HEAD:ClubRecetasCompartidas/Models/TarjetaRecetaViewModel.cs
        public int IdReceta { get; set; }

        public string Nombre { get; set; }

        public int TiempoElaboracion { get; set; }

        public string Creador { get; set; }

        public string NombreDificultad { get; set; }
        public bool EsFavorita { get; set; }

        public bool EsFavorita { get; set; } = false;

        public byte[] FotoPrincipal { get; set; } = null;

        public List<string> ListTipoComida { get; set; } = new List<string>();

        public static TarjetaRecetaViewModel FromReceta(Receta r) => new TarjetaRecetaViewModel()
        {
            IdReceta = r.IdReceta,
            Nombre = r.Nombre,
            TiempoElaboracion = r.TiempoElaboracion,
            Creador = r.FkUsuarioNavigation.NickName,
            NombreDificultad = r.FkDificultadNavigation.Nombre,
            FotoPrincipal = r.Foto.FirstOrDefault()?.Imagen
        };

        // necesito solo la primera foto de la receta, no todas, para mostrarla en la tarjeta de la receta
        //no se como ponerlo
        //public virtual ICollection<Foto> Foto { get; set; } = new List<Foto>();

        //public virtual ICollection<RecetaTipoComida> RecetaTipoComida { get; set; } = new List<RecetaTipoComida>();

        //public virtual ICollection<UsuarioFavorito> UsuarioFavorito { get; set; } = new List<UsuarioFavorito>();
    }
}

