using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_prueba
{
    internal class Loro : Mascota
    {
        //Nuevo atributo propio de loro
        public bool Habla { get; set; }
        //Constructor
        public Loro(int id, string nombre, string especie,
                    string raza, string sexo, double peso, bool habla)
            : base(id, nombre, especie, raza, sexo, peso)
        {
            Habla = habla;
        }
        //Método obligatorio porque viene abstracto
        public override void HacerRuido()
        {
            Console.WriteLine("El loro habla: ¡Hola! ¡Qué tal!");
        }

        //Método propio de loro
        /* base.MostrarInfoBase() sirve para que después de los atributos 
         * que ya están en la clase padre, se muestre el atributo único que 
         * tiene cada clase hija abajo de esa información ya escrita*/
        public override void MostrarInfoBase()
        {
            base.MostrarInfoBase();

            //Mostrar el atributo único de la clase Loro pero que sea con un if porque si es false no muestra su atributo unico

            Console.WriteLine($"Habla: {Habla}");
        }
    }
}
