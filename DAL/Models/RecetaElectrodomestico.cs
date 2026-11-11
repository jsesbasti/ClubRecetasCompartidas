using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class RecetaElectrodomestico
{
    public int IdRecetaElectrodomestico { get; set; }

    public int FkReceta { get; set; }

    public int FkElectrodomestico { get; set; }

    public virtual Electrodomestico FkElectrodomesticoNavigation { get; set; } = null!;

    public virtual Receta FkRecetaNavigation { get; set; } = null!;
}
