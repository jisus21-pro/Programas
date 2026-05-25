using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_prueba
{
    public abstract class Mascota
    {
        //Atributos
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Especie { get; set; }
        public string Raza { get; set; }
        public string Sexo { get; set; }
        public double Peso { get; set; }

        //Metodos
        public Mascota(int id, string nombre, string especie, string raza, string sexo, double peso)
        {
            Id = id;
            Nombre = nombre;
            Especie = especie;
            Raza = raza;
            Sexo = sexo;
            Peso = peso;
        }

        public abstract void HacerRuido();

        public virtual void MostrarInfoBase()
        {
            Console.WriteLine($"Paciente- ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Especie: {Especie}");
            Console.WriteLine($"Raza: {Raza}");
            Console.WriteLine($"Sexo: {Sexo}");
            Console.WriteLine($"Peso: {Peso} kg");
        }
    }
}
