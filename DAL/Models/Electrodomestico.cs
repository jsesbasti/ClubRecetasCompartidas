using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Electrodomestico
{
    public int IdElectrodomestico { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<RecetaElectrodomestico> RecetaElectrodomestico { get; set; } = new List<RecetaElectrodomestico>();
}
