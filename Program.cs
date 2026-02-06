using System;
using System.Collections.Generic;
using ConsoleProject.Core;
using ConsoleProject.Application;

namespace ConsoleProject
{
    class Program
    {
        static void Main(string[] args)
        {
            ArticuloService articuloService = new ArticuloService();

            Console.WriteLine("--- Todos los Artículos ---");
            DisplayArticulos(articuloService.GetAllArticulos());

            Console.WriteLine("\n--- Artículos con Stock Menor a 10 ---");
            DisplayArticulos(articuloService.GetArticulosLowStock());

            Console.WriteLine("\n--- Agregando un Nuevo Artículo ---");
            Articulo nuevoArticulo = new Articulo("Monitor Curvo", "MON002", "Silver", "LG", 450.00m, 7);
            articuloService.AddArticulo(nuevoArticulo);
            Console.WriteLine($"Artículo agregado: {nuevoArticulo.Nombre}");

            Console.WriteLine("\n--- Todos los Artículos Después de Agregar Uno Nuevo ---");
            DisplayArticulos(articuloService.GetAllArticulos());
        }

        static void DisplayArticulos(List<Articulo> articulos)
        {
            if (articulos == null || articulos.Count == 0)
            {
                Console.WriteLine("No hay artículos para mostrar.");
                return;
            }
            foreach (var articulo in articulos)
            {
                Console.WriteLine(articulo);
            }
        }
    }
}