using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class RecetaTipoComida
{
    public int IdRecetaTipoComida { get; set; }

    public int FkReceta { get; set; }

    public int FkTipoComida { get; set; }

    public virtual Receta FkRecetaNavigation { get; set; } = null!;

    public virtual TipoComida FkTipoComidaNavigation { get; set; } = null!;
}
