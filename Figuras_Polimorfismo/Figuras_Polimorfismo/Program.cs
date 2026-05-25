using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Figuras_Polimorfismo
{
    abstract class Figura
    {
        //Atributos

        public string Nombre { get; set; }

        //Constructores

        public Figura() { }
        public Figura(string nombre) => Nombre = nombre;

        public abstract double CalcularArea();
    }
    //Fin clase figura

    class Circulo : Figura
    {
        //Atributos
        public double Radio { get; set; }
        //Constructores
        public Circulo() { }
        public Circulo(string nombre, double radio) : base(nombre) => Radio = radio;
        //Método
        public override double CalcularArea()
        {
            return Math.PI * Math.Pow(Radio, 2);
        }
    }

    class Rectangulo : Figura
    {
        //Atributos
        public double Largo { get; set; }
        public double Ancho { get; set; }
        //Constructores
        public Rectangulo() { }
        public Rectangulo(string nombre, double largo, double ancho) : base(nombre)
        {
            Largo = largo;
            Ancho = ancho;
        }
        //Método
        public override double CalcularArea()
        {
            return Largo * Ancho;
        }
    }

    class Triangulo : Figura
    {
        //Atributos
        public double Base { get; set; }
        public double Altura { get; set; }
        //Constructores
        public Triangulo() { }
        public Triangulo(string nombre, double baseTriangulo, double altura) : base(nombre)
        {
            Base = baseTriangulo;
            Altura = altura;
        }
        //Método
        public override double CalcularArea()
        {
            return (Base * Altura) / 2;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("======Polimorfismo======");

            Circulo circulo = new Circulo("Círculo 1", 5);
            Console.WriteLine($"Área del {circulo.Nombre}: {circulo.CalcularArea():F2}");

            Rectangulo rectangulo = new Rectangulo("Rectángulo 1", 4, 6);
            Console.WriteLine($"Área del {rectangulo.Nombre}: {rectangulo.CalcularArea():F2}");

            Triangulo triangulo = new Triangulo("Triángulo 1", 3, 5);
            Console.WriteLine($"Área del {triangulo.Nombre}: {triangulo.CalcularArea():F2}");

            Console.ReadLine();

            List<Figura> figuras = new List<Figura>()
            {
                new Circulo("Círculo", 12),
                new Rectangulo("Rectángulo", 6, 8),
                new Triangulo("Triángulo", 12, 10)
            };

            foreach (Figura figura in figuras)
            {
                Console.WriteLine($"Área del {figura.Nombre}: {figura.CalcularArea()}");
            }

            Console.ReadLine();
        }
    }
}
