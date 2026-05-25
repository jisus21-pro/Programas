using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace uso_arreglos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] edades = {22, 45, 80, 17, 4};
            Console.WriteLine("Recorrer un arreglo");
            for (int i = 0; i < edades.Length; i++)
            {
                Console.WriteLine($"La edad {i+1} es { edades[i]}");
            }

            Console.WriteLine("Recorrer el arreglo con foreach");
            foreach (int edad in edades)
            {
                Console.WriteLine($"{edad}");
            }

            //Con nombres
            
            string[] nombres = { "Jorge", "Dianita", "David", "Alejandro", "Arleni"};
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"El nombre {i + 1} es {nombres[i]}");
            }

            Array.Reverse( nombres );

            Console.WriteLine("Recorrer el arreglo con foreach");
            foreach (string nombre in nombres)
            {
                Console.WriteLine($"{nombre}");
            }

            //Arreglo que promedie
            double[] numeros = new double[5];
            double suma = 0;

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.WriteLine($"Ingrese el número {i+1}: ");
                numeros[i] = double.Parse(Console.ReadLine());
                suma += numeros[i];
            }

            double promedio = suma / numeros.Length;
            Console.WriteLine($"El promedio es: {promedio}");

            Console.ReadKey();
        }
    }
}
