using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndiceDeMasaCorporal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string estado;

            Console.WriteLine("Indice de masa corporal");
            Console.WriteLine("-----------------------");
            
            Console.WriteLine("\nIngrese su peso en kg: ");
            double peso = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese su estatura en metros: ");
            double estatura = Convert.ToDouble(Console.ReadLine());

            double imc = peso / (estatura*estatura);

            if (imc < 18.5) 
            {
                estado = "Peso bajo";
            }
            else if (imc >= 18.5 && imc < 25)
            {
                estado = "Peso normal";
            }
            else if (imc >= 25 &&  imc < 30)
            {
                estado = "Sobrepeso";
            }
            else if (imc >= 30 && imc < 40)
            {
                estado = "Obesidad";
            }
            else
            {
                estado = "Obesidad extrema";
            }

            Console.WriteLine("Resultado");
            Console.WriteLine("-----------------------");
            Console.WriteLine("\nIndice de massa corporal: {0}", imc);
            Console.WriteLine("Estado nutricional: {0}", estado);

            Console.WriteLine("Presione cualquier tecla para salir");
            Console.ReadKey();
        }
    }
}