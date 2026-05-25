using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesGenericas
{
    class Caja <T>
    {
        //campo privado de tipo T
        private T Contenido;

        //constructor que recibe al tipo T
        public Caja(T contenido)
        {
            Contenido = contenido;
        }

        //Métodos genéricos
        public void Guardar (T nuevoContenido)
        {
            Contenido = nuevoContenido;
        }
        public T Obtener ()
        {
            return Contenido;
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"El valor de contenido es: {Contenido}");
            Console.WriteLine($"El tipo de dato de contenido es: {typeof(T).Name}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Instanciando la clase Caja con diferentes valores:");

            //Istanciar la clase Caja con un valor de tipo int
            Caja<int> nuevaCaja = new Caja<int>(100);
            Console.WriteLine("\nInstanciando la clase Caja con un valor de tipo int:");
            nuevaCaja.MostrarDatos();
            nuevaCaja.Guardar(200);
            nuevaCaja.MostrarDatos();
            int valor = nuevaCaja.Obtener();
            Console.WriteLine($"El valor es: {valor}");

            //Istanciar la clase Caja con un valor de tipo long
            Caja<long> nuevaCaja2 = new Caja<long>(10000000000);
            Console.WriteLine("\nInstanciando la clase Caja con un valor de tipo long:");
            nuevaCaja2.MostrarDatos();
            nuevaCaja2.Guardar(20000000000);
            nuevaCaja2.MostrarDatos();
            long valor2 = nuevaCaja2.Obtener();
            Console.WriteLine($"El valor es: {valor2}");

            //Istanciar la clase Caja con un valor de tipo double
            Caja<double> nuevaCaja3 = new Caja<double>(3.14);
            Console.WriteLine("\nInstanciando la clase Caja con un valor de tipo double:");
            nuevaCaja3.MostrarDatos();
            nuevaCaja3.Guardar(2.718);
            nuevaCaja3.MostrarDatos();
            double valor3 = nuevaCaja3.Obtener();
            Console.WriteLine($"El valor es: {valor3}");

            //Istanciar la clase Caja con un valor de tipo string
            Caja<string> nuevaCaja4 = new Caja<string>("Hola Mundo");
            Console.WriteLine("\nInstanciando la clase Caja con un valor de tipo string:");
            nuevaCaja4.MostrarDatos();
            nuevaCaja4.Guardar("Adiós Mundo");
            nuevaCaja4.MostrarDatos();
            string valor4 = nuevaCaja4.Obtener();
            Console.WriteLine($"El valor es: {valor4}");

            //Istanciar la clase Caja con un valor de tipo decimal
            Caja<decimal> nuevaCaja5 = new Caja<decimal>(19.99m);
            Console.WriteLine("\nInstanciando la clase Caja con un valor de tipo decimal:");
            nuevaCaja5.MostrarDatos();
            nuevaCaja5.Guardar(29.99m);
            nuevaCaja5.MostrarDatos();
            decimal valor5 = nuevaCaja5.Obtener();
            Console.WriteLine($"El valor es: {valor5}");

            Console.ReadLine();

        }
    }
}
