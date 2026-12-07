using ClubRecetasCompartidas.Dal.Models;

namespace ClubRecetasCompartidas.Models
{
    public class DetalleRecetaViewModel
    {

        public int IdReceta { get; set; }

        public string Nombre { get; set; }

        public bool EstaAceptada { get; set; }

        public short NumeroComensales { get; set; }

        public int TiempoElaboracion { get; set; }

        public DateOnly FechaCreacion { get; set; }

        public string Elaboracion { get; set; }

        public int FkUsuario { get; set; }

        public int FkDificultad { get; set; }

        public virtual Dificultad FkDificultadNavigation { get; set; }

        public virtual Usuario FkUsuarioNavigation { get; set; }

        public virtual ICollection<Foto> Foto { get; set; } = new List<Foto>();

        public virtual ICollection<RecetaElectrodomestico> RecetaElectrodomestico { get; set; } = new List<RecetaElectrodomestico>();

        public virtual ICollection<RecetaIngrediente> RecetaIngrediente { get; set; } = new List<RecetaIngrediente>();

        public virtual ICollection<RecetaTipoComida> RecetaTipoComida { get; set; } = new List<RecetaTipoComida>();

        public virtual ICollection<UsuarioFavorito> UsuarioFavorito { get; set; } = new List<UsuarioFavorito>();
    }
}
