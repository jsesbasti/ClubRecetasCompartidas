using System.Diagnostics;
using DAL.Services;

namespace DAL;

public class Program
{
    public static async Task Main()
    {
        try
        {
            var filas = await RecetasService.ListarAsync();
            foreach (var fila in filas)
                RecetasService.Mostrar(fila);
            return;
        }
        catch (Exception e)
        {
            Debug.WriteLine(e.Message);
        }
    }


}