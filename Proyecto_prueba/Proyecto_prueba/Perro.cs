using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_prueba
{
    internal class Perro : Mascota
    {
        //Nuevo atributo propio de perro
        public bool Vacunado { get; set; }

        //Constructor se hereda de la clase padre y se le agrega el nuevo atributo
        public Perro(int id, string nombre, string especie,
                      string raza, string sexo, double peso, bool vacunado)
            : base(id, nombre, especie, raza, sexo, peso)
        {
            Vacunado = vacunado;
        }

        //Método obligatorio porque viene abstracto
        public override void HacerRuido()
        {
            Console.WriteLine("El perro ladra: ¡Guau Guau!");
        }

        //Método propio de perro
        /* base.MostrarInfoBase() sirve para que después de los atributos 
         * que ya están en la clase padre, se muestre el atributo único que 
         * tiene cada clase hija abajo de esa información ya escrita*/
        public override void MostrarInfoBase()
        {
            base.MostrarInfoBase();

            Console.WriteLine($"Vacunado: {Vacunado}");
        }
    }
}
