using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escala_Temperaturas
{
    internal class Program
    {
        static void header()
        {
            Console.WriteLine("Escala de Temperaturas");
            Console.WriteLine("-------------------------------------------------------");
        }

        //Función Fahrenheit a Celsius
        static double fac(double num_1)
        {
            return (num_1 - 32) / 1.8;
        }

        //Función Fahrenheit a Kelvin
        static double fak(double num_1)
        {

            return (num_1 - 32) / 1.8 + 273.15;
        }

        //Función Celsius a Kelvin
        static double cak(double num_1)
        {
            return num_1 + 273.15;
        }

        //Función Celsius a Fahrenheit
        static double caf(double num_1)
        {
            return (num_1 * 1.8) + 32;
        }

        //Función Kelvin a Celsius
        static double kac(double num_1)
        {
            return num_1 - 273.15;
        }

        //Función Kelvin a Fahrenheit
        static double kaf(double num_1)
        {
            return (num_1 - 273.15) * 1.8 +32;
        }

        static void Main(string[] args)
        {

            header();

            //Switch
            Console.WriteLine("Selecciona una opción a) °F a °C, b) °F a °K, c) °C a °K, d) °C a °F, e) °K a °C ó f) °K a °F: ");
            string op = Console.ReadLine();

            Console.Write("Ingrese un valor:");
            double num_1 = double.Parse(Console.ReadLine());

            double op1 = fac(num_1);
            double op2 = fak(num_1);
            double op3 = cak(num_1);
            double op4 = caf(num_1);
            double op5 = kac(num_1);
            double op6 = kaf(num_1);

            //Uso del Switch
            switch (op)
            {
                case "a":
                    Console.WriteLine("La escala de °F a °C es: " + op1);
                    break;
                case "b":
                    Console.WriteLine("La escala de °F a °k es: " + op2);
                    break;
                case "c":
                    Console.WriteLine("La escala de °C a °K es: " + op3);
                    break;
                case "d":
                    Console.WriteLine("La escala de °C a °F es: " + op4);
                    break;
                case "e":
                    Console.WriteLine("La escala de °K a °C es: " + op5);
                    break;
                case "f":
                    Console.WriteLine("La escala de °K a °F es: " + op6);
                    break;
            }

            Console.ReadKey();  
        }
    }
}
