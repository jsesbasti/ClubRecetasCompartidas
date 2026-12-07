using DAL.Datos;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public static class ConexionEf
{
    public static ClubRecetasCompartidasContext CrearContexto()
    {
        var opciones =
            new DbContextOptionsBuilder<ClubRecetasCompartidasContext>();
        opciones.UseSqlServer(Configuracion.Cadena);
        return new ClubRecetasCompartidasContext(opciones.Options);
    }
}