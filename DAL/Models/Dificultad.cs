using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Dificultad
{
    public int IdDificultad { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Receta> Receta { get; set; } = new List<Receta>();
}
