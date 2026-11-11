using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Datos
{
    public static class TipoUsuarioDato
    {
        public static async Task<List<TipoUsuario>> ListarAsync()
        {
            using var db = ConexionEf.CrearContexto();
            var filas = db.TipoUsuario.ToList();
            return filas;
        }
    }
}
