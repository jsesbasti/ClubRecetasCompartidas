namespace DAL.DTOs;

public class ModificarRecetaDto
{
    public string? Nombre { get; set; }
    public bool? EstaAceptada { get; set; }
    public short? NumeroComensales { get; set; }
    public int? TiempoElaboracion { get; set; }
    public string? Elaboracion { get; set; }
    public int? FkDificultad { get; set; }

    public List<LineaIngredienteDto>? Ingredientes { get; set; }
    public List<int>? Electrodomesticos { get; set; }
    public List<int>? TiposComida { get; set; }
}