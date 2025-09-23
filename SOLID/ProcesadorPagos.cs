using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    public class ProcesadorPagos
    {
        public void Procesar(decimal monto, string metodo)
        {
            if (metodo == "TarjetaCredito")
            {
                Console.WriteLine($"Procesando {monto} con tarjeta de crédito...");
                // Lógica para tarjeta: validación, autorización, etc.
            }
            else if (metodo == "Transferencia")
            {
                Console.WriteLine($"Procesando {monto} con transferencia bancaria...");
                // Lógica para transferencia: CBU, comprobantes, etc.
            }
            else if (metodo == "PayPal")
            {
                Console.WriteLine($"Procesando {monto} con PayPal...");
                // Lógica para PayPal: conexión API, tokens, etc.
            }
            else
            {
                Console.WriteLine($"El método de pago {metodo} no está soportado.");
            }
        }
    }
}
