using DAL.Datos;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Services
{
    public static class DificultadService
    {
        public static void Mostrar(Dificultad r)
        {
            Console.WriteLine(r.IdDificultad);
            Console.WriteLine(r.Nombre);
        }

        public static async Task<List<Dificultad>> ListarAsync()
            => await DificultadDato.ListarAsync();
    }
}
