using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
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
            if (date == null && obligatorio == true)
                throw new ArgumentException("La fecha es obligatoria");
            else if (date == null && obligatorio == false)
                return;
            else
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                if (date?.Year > today.Year)
                    throw new ArgumentException("El año no puede ser mayor al actual");
                if (date?.Month > today.Month)
                    throw new ArgumentException("El mes no puede ser mayor al actual");
                if (date?.Day > today.Day)
                    throw new ArgumentException("El dia no puede ser mayor al actual");
            }
        }
    }
}
