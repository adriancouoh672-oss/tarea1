using System.Collections.Generic;
using System.Linq;
using ConsoleProject.Core;

namespace ConsoleProject.Application
{
    public class ArticuloService
    {
        private List<Articulo> _articulos;

        public ArticuloService()
        {
            _articulos = new List<Articulo>();
            // Add some initial data for testing
            _articulos.Add(new Articulo("Laptop", "LAP001", "Black", "Dell", 1200.00m, 15));
            _articulos.Add(new Articulo("Mouse", "MOU001", "Grey", "Logitech", 25.00m, 5));
            _articulos.Add(new Articulo("Keyboard", "KEY001", "Black", "Corsair", 75.00m, 8));
            _articulos.Add(new Articulo("Monitor", "MON001", "White", "Samsung", 300.00m, 20));
            _articulos.Add(new Articulo("Webcam", "WEB001", "Black", "Logitech", 50.00m, 3));
        }

        public void AddArticulo(Articulo articulo)
        {
            _articulos.Add(articulo);
        }

        public List<Articulo> GetAllArticulos()
        {
            return _articulos;
        }

        public List<Articulo> GetArticulosLowStock(int threshold = 10)
        {
            return _articulos.Where(a => a.Stock < threshold).ToList();
        }
    }
}
