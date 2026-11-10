using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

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
