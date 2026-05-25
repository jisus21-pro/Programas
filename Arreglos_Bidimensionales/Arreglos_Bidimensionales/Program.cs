using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arreglos_Bidimensionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Recorrer tipos de arreglos bidimensionales (matrices)");
            Console.WriteLine("-----------------------------------------------------");

            int[,] matriz = {{50, 70 },
                             {31, 40 }
                            };
            int suma = 0;
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    /*Suma de todos los elementos de la matriz*/
                    suma += matriz [i, j];
                    /*Muestra uno por uno cada uno de los valores de la matriz*/
                    Console.WriteLine($"Ciclo actual: {matriz[i, j]}");
                }
                /*Muestra el resultado de la suma
                 Tiene que ser despues del for, si no manda error*/
                Console.WriteLine($"La suma total es: {suma}");
            }
            Console.ReadLine();
        }
    }
}
