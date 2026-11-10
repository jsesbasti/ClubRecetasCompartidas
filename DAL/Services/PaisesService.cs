using DAL.Datos;

namespace DAL.Services
{
    public static class PaisesService
    {
        public static Task<int> BuscarNombre(string nombre)
        {
            return Paises.BuscarNombre(nombre);
        }
    }
}
