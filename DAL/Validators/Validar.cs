using DAL.DTOs;

namespace DAL.Validators
{
    public static class Validar
    {
        public static void Id(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Los ID deben ser un entero mayor a 0");
        }

        // Lista de ids (electrodomésticos, tipos de comida...): todos válidos y sin repetir
        public static void Ids(IEnumerable<int> ids, string nombre)
        {
            var vistos = new HashSet<int>();
            foreach (var id in ids)
            {
                Id(id);
                if (!vistos.Add(id))
                    throw new ArgumentException($"El {nombre} {id} está repetido");
            }
        }

        public static void Positivo(int valor, string campo)
        {
            if (valor <= 0)
                throw new ArgumentException($"{campo} debe ser mayor a 0");
        }

        public static void Texto(string? texto, int maximo, bool obligatorio)
        {
            if (obligatorio && string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException(
                "Falta un texto obligatorio.");
            if (texto is not null && texto.Length > maximo)
                throw new ArgumentException(
                $"Un texto supera los {maximo} caracteres.");
        }

        public static void LineasIngrediente(IEnumerable<LineaIngredienteDto> lineas)
        {
            var vistos = new HashSet<int>();
            foreach (var linea in lineas)
            {
                Id(linea.IdIngrediente);
                Id(linea.IdUnidad);
                if (!double.IsFinite(linea.Cantidad) || linea.Cantidad <= 0)
                    throw new ArgumentException("La cantidad de un ingrediente debe ser mayor a 0");
                if (!vistos.Add(linea.IdIngrediente))
                    throw new ArgumentException($"El ingrediente {linea.IdIngrediente} está repetido en la receta");
            }
            if (vistos.Count == 0)
                throw new ArgumentException("La receta debe tener al menos un ingrediente");
        }

        public static void Fecha(DateOnly? date, bool obligatorio)
        {
            if (date is null)
            {
                if (obligatorio)
                    throw new ArgumentException("La fecha es obligatoria");
                return;
            }
            if (date > DateOnly.FromDateTime(DateTime.Now))
                throw new ArgumentException("La fecha no puede ser posterior a hoy");
        }
    }
}
