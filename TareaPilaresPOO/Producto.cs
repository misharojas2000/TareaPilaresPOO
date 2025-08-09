using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPilaresPOO
{
    public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public double IVA { get; set; }
        public int Cantidad { get; set; }
        public double Descuento { get; set; }
        protected double PrecioConIVA { get; set; }

        public Producto(string nombre, double precio)
        {
            Nombre = nombre;
            Precio = precio;
            IVA = 0.12;
            PrecioConIVA = Precio * (1 + IVA);
        }
        public virtual double CalcularPrecioFinal()
        {
            return PrecioConIVA - Descuento;
        }

    }

    public class ProductoFisico : Producto
    {
        public double Peso { get; set; }
        public double CostoEnvio { get; set; }
        public int CantidadDisponible { get; set; }
        public ProductoFisico (string nombre, double precio, double peso, int cantidadDisponible) : base(nombre, precio)
        {
            Peso = peso;
            CantidadDisponible = cantidadDisponible;
            CalcularCostoEnvio();
        }
        public void CalcularCostoEnvio()
        {
            CostoEnvio = Peso * 0.5;
        }
        public override double CalcularPrecioFinal()
        {
            return base.CalcularPrecioFinal() + CostoEnvio;
        }
    }

    public class ProductoDigital : Producto
    {
        string Formato { get; set; }
        public ProductoDigital(string nombre, double precio, string formato) : base(nombre, precio)
        {
            Formato = formato;
        }

        public void GenerarLinkDescarga()
        {
            Console.WriteLine($"Link de descarga generado para el producto {Nombre} en formato {Formato}.");
        }

        public override double CalcularPrecioFinal()
        {
            return base.CalcularPrecioFinal();
        }
    }
}
