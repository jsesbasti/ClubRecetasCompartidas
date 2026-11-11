namespace DAL.DTOs;

// Los campos a null no se modifican
public class ModificarUsuarioDto
{
    public string? NickName { get; set; }
    public string? Password { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Email { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public int? FkPais { get; set; }
    public int? FkTipoUsuario { get; set; }
}
