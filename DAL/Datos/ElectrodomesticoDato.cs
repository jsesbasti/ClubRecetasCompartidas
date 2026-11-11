using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Datos
{
    public static class ElectrodomesticoDato
    {

        public static async Task<List<Electrodomestico>> ListarAsync()
        {
            using var db = ConexionEf.CrearContexto();
            var filas = db.Electrodomestico.ToList();
            return filas;


        }

        public static async Task<int> CrearAsync(Electrodomestico e)
        {
            using var db = ConexionEf.CrearContexto();
            db.Electrodomestico.Add(e);
            await db.SaveChangesAsync();
            return e.IdElectrodomestico;
        }

        public static async Task BorrarAsync(int id)
        {
            using var db = ConexionEf.CrearContexto();
            var electro = await db.Electrodomestico.FindAsync(id);
            if (electro != null)
            {
                db.Electrodomestico.Remove(electro);
                await db.SaveChangesAsync();
            }
        }

        public static async Task ModificarElectrodomestico(int id, Electrodomestico e)
        {
            using var db = ConexionEf.CrearContexto();
            var electro = await db.Electrodomestico.FindAsync(id);
            if (electro != null)
            {
                electro.Nombre = e.Nombre;
                await db.SaveChangesAsync();
            }
        }
    }
}

