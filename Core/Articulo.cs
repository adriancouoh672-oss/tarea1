namespace ConsoleProject.Core
{
    public class Articulo
    {
        public string Nombre { get; set; }
        public string SKU { get; set; }
        public string Color { get; set; }
        public string Marca { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Articulo(string nombre, string sku, string color, string marca, decimal precio, int stock)
        {
            Nombre = nombre;
            SKU = sku;
            Color = color;
            Marca = marca;
            Precio = precio;
            Stock = stock;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre}, SKU: {SKU}, Color: {Color}, Marca: {Marca}, Precio: {Precio:C}, Stock: {Stock}";
        }
    }
}
