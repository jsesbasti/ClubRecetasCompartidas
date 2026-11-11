using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Datos
{
    public static class DificultadDato
    {
        public static async Task<List<Dificultad>> ListarAsync()
        {
            using var db = ConexionEf.CrearContexto();
            var filas = db.Dificultad.ToList();
            return filas;
        }
    }
}
