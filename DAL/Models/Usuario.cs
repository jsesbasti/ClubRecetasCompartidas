using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string NickName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string Email { get; set; } = null!;

    public DateOnly? FechaNacimiento { get; set; }

    public DateOnly FechaRegistro { get; set; }

    public int FkTipoUsuario { get; set; }

    public int FkPais { get; set; }

    public virtual Pais FkPaisNavigation { get; set; } = null!;

    public virtual TipoUsuario FkTipoUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Receta> Receta { get; set; } = new List<Receta>();

    public virtual ICollection<UsuarioFavorito> UsuarioFavorito { get; set; } = new List<UsuarioFavorito>();
}
