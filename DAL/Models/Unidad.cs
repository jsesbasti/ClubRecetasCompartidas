using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Unidad
{
    public int IdUnidad { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<RecetaIngrediente> RecetaIngrediente { get; set; } = new List<RecetaIngrediente>();
}
