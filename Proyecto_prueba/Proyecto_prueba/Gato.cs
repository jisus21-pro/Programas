using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_prueba
{
    internal class Gato : Mascota
    {
        //Nuevo atributo propio de gato
        public bool EsDomestico { get; set; }

        //Constructor
        public Gato(int id, string nombre, string especie,
                    string raza, string sexo, double peso, bool esDomestico)
            : base(id, nombre, especie, raza, sexo, peso)
        {
            EsDomestico = esDomestico;
        }

        //Método obligatorio porque viene abstracto
        public override void HacerRuido()
        {
            Console.WriteLine("El gato maúlla: ¡Miau Miau!");
        }

        //Método propio de gato
        /* base.MostrarInfoBase() sirve para que después de los atributos 
         * que ya están en la clase padre, se muestre el atributo único que 
         * tiene cada clase hija abajo de esa información ya escrita*/
        public override void MostrarInfoBase()
        {
            base.MostrarInfoBase();
            Console.WriteLine($"Es doméstico: {EsDomestico}");
        }
    }
}