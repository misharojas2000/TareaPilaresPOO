using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPilaresPOO
{
    public enum EstadoOrden
    {
        Pendiente,
        Confirmada,
        Cancelada
    }
    public class Orden
    {
        public Cliente Cliente { get; private set; }
        public Carrito Carrito { get; private set; }
        public EstadoOrden Estado { get; private set; }
        public IPago MetodoPago { get; private set; }


        public Orden(Cliente cliente, Carrito carrito, IPago metodoPago)
        {
            Cliente = cliente;
            Carrito = carrito;
            MetodoPago = metodoPago;
            Estado = EstadoOrden.Pendiente;
        }

        public void MostrarResumen()
        {
            Console.WriteLine($"Resumen de la orden para el cliente: {Cliente.Nombre}");
            Carrito.MostrarProductos();
            double total = 0;
            foreach (var producto in Carrito.GetProductos())
            {
                total += producto.CalcularPrecioFinal();
            }
            Console.WriteLine($"Total a pagar: Q{total:0.00}");
            Console.WriteLine($"Estado de la orden: {Estado}");
        }

        public bool Confirmar()
        {
            double total = 0;
            foreach (var producto in Carrito.GetProductos())
            {
                total += producto.CalcularPrecioFinal();
            }

            bool pagoExitoso = MetodoPago.ProcesarPago(Cliente, total);
            if (pagoExitoso)
            {
                Estado = EstadoOrden.Confirmada;
                Console.WriteLine("Orden confirmada exitosamente.");
                return true;
            }
            else
            {
                Console.WriteLine("Pago fallido. Orden no confirmada.");
                return false;
            }
        }

        public void Cancelar()
        {
            Estado = EstadoOrden.Cancelada;
            Console.WriteLine("Orden cancelada.");
        }
    }
}
