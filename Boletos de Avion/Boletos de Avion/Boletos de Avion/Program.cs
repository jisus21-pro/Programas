using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Boletos_de_Avion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tipoviaje;
            double precioUnitario = 0;
            double importeboletos;
            double descuento = 0;
            double condescuento;
            double tua;
            double ivabase;
            double iva;
            double total;
            
            Console.WriteLine("Programa de Boletos de Avión");
            Console.WriteLine("----------------------------");

            Console.Write("\nIngrese el número de boletos a adquirir: ");
            int numeroBoletos = Convert.ToInt32(Console.ReadLine());

            do
            {
                Console.Write("Ingrese el tipo de viaje (1 es Sencillo, 2 es Redondo): ");
                tipoviaje = Convert.ToInt32(Console.ReadLine());

                if (tipoviaje != 1 && tipoviaje != 2)
                {
                    Console.WriteLine("Tipo de viaje inválido. Intente nuevamente.\n");
                }

            } while (tipoviaje != 1 && tipoviaje != 2);

            if (tipoviaje == 1)
            {
                precioUnitario = 1100.00;
            }
            else
            {
                precioUnitario = 2000.00;
            }

            importeboletos = numeroBoletos * precioUnitario;

            if (tipoviaje == 2 && numeroBoletos >= 3)
            {
                descuento = importeboletos * 0.20;
            }

            condescuento = importeboletos - descuento;

            tua = condescuento * 0.12;

            ivabase = condescuento + tua;

            iva = ivabase * 0.16;

            total = ivabase + iva;

            Console.WriteLine("\nPrecios de los boletos de avión");
            Console.WriteLine("---------------------------------------------");

            Console.WriteLine($"\nNúmero de boletos: {numeroBoletos}");
            Console.WriteLine($"Importe unitario: ${precioUnitario:N2}");
            Console.WriteLine($"Importe por los boletos: ${importeboletos:N2}");
            Console.WriteLine($"Descuento: ${descuento:N2}");
            Console.WriteLine($"Importe aplicando el descuento: ${condescuento:N2}");
            Console.WriteLine($"Importe TUA (12%): ${tua:N2}");
            Console.WriteLine($"Importe al que se aplicará el IVA: ${ivabase:N2}");
            Console.WriteLine($"Importe con IVA (16%): ${iva:N2}");
            Console.WriteLine($"Total a pagar: ${total:N2}");

            Console.WriteLine("\nPresione cualquier tecla para salir");
            Console.ReadKey();
        }
    }
}
