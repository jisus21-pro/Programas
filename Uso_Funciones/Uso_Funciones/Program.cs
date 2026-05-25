using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Uso_Funciones
{
    internal class Program
    {
        //Función tipo void
        static void header()
        {
            Console.WriteLine("Bienvenido al curso de programación orientada a objetos");
            Console.WriteLine("-------------------------------------------------------");
        }

        //Función string
        static void Print_NombrePrograma (string nombre)
        {
            Console.WriteLine($"Nombre del Programa: {nombre}");
        }

        //Funciones tipo int

        //Función Suma
        static int sumar(int num_1, int num_2)
        {
            /*
            int r = num_1 + num_2;
            return r;
            */

            return num_1 + num_2;
        }

        //Función Restar
        static int restar(int num_1, int num_2)
        {

            return num_1 - num_2;
        }

        //Función Multiplicar
        static int mul(int num_1, int num_2)
        {
            return num_1 * num_2;
        }

        //Función Dividir
        static int div(int num_1, int num_2)
        {
            return num_1 / num_2;
        }

        static void Main(string[] args)
        {

            string programa = "Aprendiendo funciones";

            header();
            
            Print_NombrePrograma(programa);

            //Switch
            Console.Write("Ingrese un valor:");
            int num_1 = int.Parse(Console.ReadLine());
            Console.Write("Ingrese otro valor:");
            int num_2 = int.Parse(Console.ReadLine());

            Console.Write("Selecciona una opción a) suma, b) resta, c) multiplicación o d) división: ");
            string op = Console.ReadLine();

            int rs = sumar(num_1, num_2);
            int rr = restar(num_1, num_2);
            int rm = mul(num_1, num_2);
            int rd = div(num_1, num_2);
            Console.WriteLine($"El resultado de la función es: {rs}");

            //Uso del Switch
            switch (op)
            {
                case "a":
                    Console.WriteLine(rs);
                    break;
                case "b":
                    Console.WriteLine(rr);
                    break;
                case "c":
                    Console.WriteLine(rm);
                    break;
                case "d":
                    Console.WriteLine(rd);
                    break;
            }

            Console.ReadKey();
        }
    }
}
