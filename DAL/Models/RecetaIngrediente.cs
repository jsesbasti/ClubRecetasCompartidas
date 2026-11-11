using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class RecetaIngrediente
{
    public int IdRecetaIngrediente { get; set; }

    public double Cantidad { get; set; }

    public int FkReceta { get; set; }

    public int FkIngrediente { get; set; }

    public int FkUnidad { get; set; }

    public virtual Ingrediente FkIngredienteNavigation { get; set; } = null!;

    public virtual Receta FkRecetaNavigation { get; set; } = null!;

    public virtual Unidad FkUnidadNavigation { get; set; } = null!;
}
