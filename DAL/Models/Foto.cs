using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Foto
{
    public int IdRecetaFoto { get; set; }

    public string Nombre { get; set; } = null!;

    public int FkReceta { get; set; }

    public virtual Receta FkRecetaNavigation { get; set; } = null!;
}
