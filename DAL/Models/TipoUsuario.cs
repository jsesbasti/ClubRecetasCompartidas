using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class TipoUsuario
{
    public int IdTipoUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
