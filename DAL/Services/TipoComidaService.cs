using DAL.Datos;
using DAL.Models;
using DAL.Validators;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Services
{
    public static class TipoComidaService
    {
        public static async Task<List<TipoComida>> ListarAsync()
          => await TipoComidaDato.ListarAsync();



        public static async Task<TipoComida> BuscarPorIdAsync(int id)
          => await TipoComidaDato.BuscarPorIdAsync(id);

        public static async Task<TipoComida> BuscarPorNombreAsync(string nombre)
          => await TipoComidaDato.BuscarPorNombreAsync(nombre);
        
        public static async Task<int> CrearAsync(TipoComida tipo)
        {
            
              if(await ValidarTipoComidaAsync(tipo))
            {
                throw new Exception("Ya existe un tipo de comida con ese nombre.");
            }
            return await TipoComidaDato.CrearAsync(tipo);
        }   

        public static async Task BorrarAsync(int id)
        {
            await TipoComidaDato.BorrarAsync(id);
        }
        public static async Task<bool> ValidarTipoComidaAsync(TipoComida tipo)
        {
            Validar.Texto(tipo.Nombre, 50, true);
            return await TipoComidaDato.ExisteNombreAsync(tipo.Nombre);
         }
        public static void Mostrar(TipoComida t)
        {
            Console.WriteLine(t.IdtipoComida + " - " + t.Nombre);
        }

    }
}
