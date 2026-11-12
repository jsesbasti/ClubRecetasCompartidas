using DAL.Datos;
using DAL.Exceptions;
using DAL.Models;
using DAL.Validators;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DAL.Services
{
    public static  class PaisService
    {
        public static void Mostrar(Pais p)
           => Console.WriteLine($"{p.IdPais} => {p.Nombre}");

        public static async Task<List<Pais>> ListarAsync()
            => await PaisDato.ListarAsync();

         public static async Task<Pais> BuscarAsync(int id)
        {
            Validar.Id(id);
            return await PaisDato.BuscarAsync(id);
        }
        public static async Task<int> CrearAsync(Pais p)   
        {
            Validar.Texto(p.Nombre, 50, true);
            if (await PaisDato.BuscarNombreAsync(p.Nombre))
                throw new InvalidOperationException($"Ya existe un pais llamado '{p.Nombre}'");
            return await PaisDato.CrearAsync(p);
           
        }
        public static async Task<int> ActualizarAsync(Pais p)
        {
            Validar.Id(p.IdPais);
            Validar.Texto(p.Nombre, 50, true);
            if (await PaisDato.BuscarNombreAsync(p.Nombre))
                throw new InvalidOperationException($"Ya existe un pais llamado '{p.Nombre}'");
            return await PaisDato.ActualizarAsync(p);

        }
        public static async Task<bool> BorrarAsync(int id)
        {
            Validar.Id(id);
            return await PaisDato.BorrarAsync(id);
        
        }
        public static async Task<bool> BuscarNombreAsync(string nombre)
        {
            Validar.Texto(nombre, 50, true);
            return await PaisDato.BuscarNombreAsync(nombre);    
        }
    }
}
