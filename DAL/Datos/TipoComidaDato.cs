using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Datos
{
    public static class TipoComidaDato
    {
        public static async Task<List<TipoComida>> ListarAsync()
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();

                var filas = db.TipoComida.ToList();
                return (filas);
            }
            catch (Exception e)
            {
                throw new Exception("Error al listar los tipos de comida." + " Detalles: " + e.Message);
            }
        }

        public static async Task<TipoComida> BuscarPorIdAsync(int id)
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();
                var fila = db.TipoComida.Find(id);
                return (fila);
            }
            catch (Exception e)
            {
                throw new Exception("No se encontró un tipo de comida con ese id"+ " Detalles: " + e.Message);
            }   
}
        public static async Task<TipoComida> BuscarPorNombreAsync(string nombre)
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();
                var fila = db.TipoComida.FirstOrDefault(x => x.Nombre == nombre);
                return (fila);
            }
            catch (Exception e)
            {
                throw new Exception("No se encontró un tipo de comida con ese nombre." + " Detalles: " + e.Message);
            }
        }
        public static async Task<int> CrearAsync(TipoComida tipo)
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();
                db.TipoComida.Add(tipo);
                await db.SaveChangesAsync();
                return tipo.IdtipoComida;
            }
            catch (Exception e)
            {
                throw new Exception("No se ha podido crear el tipo de comida." + " Detalles: " + e.Message);
            
        }
        }
        public static async Task BorrarAsync(int id)
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();
                var tipo = db.TipoComida.Find(id);
                if (tipo != null)
                {
                    db.TipoComida.Remove(tipo);
                    await db.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                throw new Exception("No se ha podido borrar el tipo de comida." + " Detalles: " + e.Message);
            }
        }
        public static async Task ActualizarAsync(TipoComida tipo)
        {
            try
            {
               await  using var db = ConexionEf.CrearContexto();
                db.TipoComida.Update(tipo);
                await db.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("No se ha podido actualizar el tipo de comida." + " Detalles: " + e.Message);
            }
        }
        public static async Task<bool> ExisteAsync(int id)
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();
                return db.TipoComida.Any(x => x.IdtipoComida == id);
            }
            catch (Exception e)
            {
                throw new Exception("Error al verificar la existencia del tipo de comida." + " Detalles: " + e.Message);
            }
        }
        public static async Task<bool> ExisteNombreAsync(string nombre)
        {
            try
            {
               await using var db = ConexionEf.CrearContexto();
                return db.TipoComida.Any(x => x.Nombre == nombre);
            }
            catch (Exception e)
            {
                throw new Exception("Error al verificar la existencia del tipo de comida." + " Detalles: " + e.Message);
            }
        }
       

    }
}
