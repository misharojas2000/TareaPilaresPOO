using System;
using TareaPilaresPOO;
class Program
{
    static void Main(string[] args)
    {
       
        List<Producto> inventario = new List<Producto>
        {
            new ProductoFisico("Amigurumi Conejito", 75.00, 1.00, 5),
            new ProductoFisico("Amigurumi Chimuelo", 300.00, 1.00, 2),
            new ProductoFisico("Amigurumi SpiderMan", 250.00, 1.00, 1),
            new ProductoFisico("Amigurumi Patito", 100.00, 1.00, 8),
            new ProductoFisico("Amigurumi Pinguino", 150.00, 1.00, 7),
            new ProductoDigital("Patron Conejito", 50.00, "PDF"),
            new ProductoDigital("Patron Chimuelo", 200.00, "PDF"),
            new ProductoDigital("Patron SpiderMan", 175.00, "PDF"),
            new ProductoDigital("Patron Patito", 80.00, "PDF"),
            new ProductoDigital("Patron Pinguino", 45.00, "PDF")
        };

      
        Cliente cliente = new Cliente("Mishell", 500.00, 1000.00);

      
        Carrito carrito = new Carrito();
        carrito.AgregarProducto(inventario[0]);  
        carrito.AgregarProducto(inventario[5]);  

   
        Console.WriteLine("Productos en el carrito:");
        carrito.MostrarProductos();

 
        IPago metodoPago = new PagoConTarjeta();

   
        Orden orden = new Orden(cliente, carrito, metodoPago);

   
        orden.MostrarResumen();

     
        bool exito = orden.Confirmar();

        if (exito)
        {
            Console.WriteLine("Gracias por su compra.");
        }
        else
        {
            Console.WriteLine("No se pudo procesar la compra.");
        }

        Console.ReadLine(); 
    }
}