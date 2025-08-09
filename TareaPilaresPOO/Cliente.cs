using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPilaresPOO
{
    public class Cliente
    {
        public string Nombre { get; set; }
        public double SaldoEfectivo { get; set; }
        public double SaldoTarjeta { get; set; }

        public Cliente(string nombre, double saldoEfectivo, double saldoTarjeta)
        {
            Nombre = nombre;
            SaldoEfectivo = saldoEfectivo;
            SaldoTarjeta = saldoTarjeta;
        }

        public void MostrarSaldo()
        {
            Console.WriteLine($"Saldo Efectivo: Q{SaldoEfectivo} \n Saldo Tarjeta: Q{SaldoTarjeta}");
        }
        public void AgregarSaldo(double monto, string TipoSaldo)
        {
            if (monto > 0 && TipoSaldo.ToLower() == "efectivo")
            {
                SaldoEfectivo += monto;
                Console.WriteLine($"Saldo Efectivo actualizado: Q{SaldoEfectivo}");
                return;
            }

            if (monto > 0 && TipoSaldo.ToLower() == "tarjeta")
            {
                SaldoTarjeta += monto;
                Console.WriteLine($"Saldo Tarjeta actualizado: Q{SaldoTarjeta}");
                return;
            }

            Console.WriteLine("El monto debe ser mayor a 0 y el tipo de saldo debe ser ´efectivo´ o ´tarjeta´");
            return;
        }

        public void DescontarSaldo(double monto, string TipoSaldo)
        {
            if (monto > 0 && SaldoEfectivo <= monto && TipoSaldo.ToLower() == "efectivo")
            {
                SaldoEfectivo -= monto;
                Console.WriteLine($"Saldo Efectivo actualizado: Q{SaldoEfectivo}");
                return;
            }

            if (monto > 0 && SaldoTarjeta <= monto && TipoSaldo.ToLower() == "tarjeta")
            {
                SaldoTarjeta -= monto;
                Console.WriteLine($"Saldo Tarjeta actualizado: Q{SaldoTarjeta}");
                return;
            }

            Console.WriteLine("El monto debe ser menor o igual a su saldo disponible y el tipo de saldo debe ser ´efectivo´ o ´tarjeta´");
        }
    }
}
