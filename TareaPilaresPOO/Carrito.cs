using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPilaresPOO
{
    public class Carrito
    {
        private List<Producto> productosEnCarrito = new List<Producto>();
        public List<Producto> GetProductos()
        {
            return productosEnCarrito;
        }

        public void AgregarProducto(Producto producto)
        {
            productosEnCarrito.Add(producto);
        }

        public void EliminarProducto(Producto producto)
        {
            productosEnCarrito.Remove(producto);
        }

        public void MostrarProductos()
        {
            foreach (var producto in productosEnCarrito)
            {
                Console.WriteLine($"{producto.Nombre} - Q{producto.CalcularPrecioFinal():0.00}");
            }
        }
    }
}
