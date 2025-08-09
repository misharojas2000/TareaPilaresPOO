using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TareaPilaresPOO
{
    public interface IPago
    {
        bool ProcesarPago(Cliente cliente, double monto);
    }

    public class PagoConTarjeta : IPago
    {
        public bool ProcesarPago(Cliente cliente, double monto)
        {
            if (cliente.SaldoTarjeta >= monto)
            {
                cliente.SaldoTarjeta -= monto;
                Console.WriteLine("Pago procesado exitosamente.");
                    return true;
            }
            Console.WriteLine("Saldo insuficiente en la tarjeta.");
            return false;
        }

    }

    public class  PagoEfectivo : IPago
    {
        public bool ProcesarPago(Cliente cliente, double monto)
        {
            if (cliente.SaldoEfectivo >= monto)
            {
                cliente.SaldoEfectivo -= monto;
                Console.WriteLine("Pago procesado exitosamente.");
                return true;
            }
            Console.WriteLine("Saldo efectivo insuficiente.");
            return false;
        }
    }
}
