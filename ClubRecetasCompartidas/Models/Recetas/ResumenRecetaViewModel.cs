#nullable disable
namespace ClubRecetasCompartidas.Models.Recetas
{
    public class ResumenRecetaViewModel
    {

        public int IdReceta { get; set; }
        public string Nombre { get; set; }
        public bool EstaAceptada { get; set; }
        // Con valor: la receta está rechazada y espera que el autor la corrija
        public string MotivoRechazo { get; set; }
    }
}
