using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class TipoComida
{
    public int IdtipoComida { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<RecetaTipoComida> RecetaTipoComida { get; set; } = new List<RecetaTipoComida>();
}
