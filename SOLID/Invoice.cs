using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID
{
    public class Invoice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int CustomerName { get; set; }
        public double Amount { get; set; }

        //Aplicar EL Prinvcipio de Responsabilidad Unica

        //Calcular Total con tasas 
        public double CalculateTotalWithTaxes()
        {
            return Amount * 1.21; // IVA del 21%
        }

        //Imprimir por consola
        public void PrintInvoice()
        {
            Console.WriteLine($"Factura #{Id} Cliente: {CustomerName} - Total: {CalculateTotalWithTaxes()}");
        }

        //Lógica de persistencia en archivo
        //Se debe agregar metodo para que guarde en un archivo en la ultima linea, las propiedades deben estar separadas por ;
        public void SaveToFile()
        {
            Console.WriteLine("Factura guardada en invoices.txt");
        }

        // Lógica de envío de mail
        //se debe crear un desarrollo para enviar mail adjuntanto el archivo , se debe usar SMTP y el proveedor gmail
        public void SendByEmail(string email)
        {
            Console.WriteLine($"Enviando factura #{Id} al correo {email}...");
        }
    }
}
