using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class UsuarioFavorito
{
    public int IdUsuarioFavorito { get; set; }

    public int FkUsuario { get; set; }

    public int FkReceta { get; set; }

    public virtual Receta FkRecetaNavigation { get; set; } = null!;

    public virtual Usuario FkUsuarioNavigation { get; set; } = null!;
}
