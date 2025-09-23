// See https://aka.ms/new-console-template for more information
using SOLID;

Console.WriteLine("Hello, World!");
//TODO: crear 5 clientes con sus respectivos facturas e invocar a sus metodos


// Open/close
var procesador = new ProcesadorPagos();

procesador.Procesar(1000, "TarjetaCredito");
procesador.Procesar(500, "Transferencia");
procesador.Procesar(200, "PayPal");
procesador.Procesar(150, "Cripto"); 