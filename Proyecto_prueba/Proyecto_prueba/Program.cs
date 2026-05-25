using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_prueba
{
   
    internal class Program
    {
        static void Header() //Encabezado del programa
        {
            Console.WriteLine("======================================");
            Console.WriteLine("||  Clínica Veterinaria San Patrás  ||");
            Console.WriteLine("======================================");
        }

        static void RegistrarMascota(List<Mascota> mascotas) //Función para registrar una mascota
        {
            Console.Clear();

            Console.WriteLine("===== REGISTRAR MASCOTA =====");
            Console.WriteLine("\nSeleccione la mascota que quiere registrar:");
            Console.WriteLine("\n1. Perro");
            Console.WriteLine("2. Gato");
            Console.WriteLine("3. Loro");

            Console.Write("\nIngrese una opción: ");
            int tipo = int.Parse(Console.ReadLine());


            Console.WriteLine("\nIngrese los datos de la mascota:");
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Especie: ");
            string especie = Console.ReadLine();

            Console.Write("Raza: ");
            string raza = Console.ReadLine();

            Console.Write("Sexo: ");
            string sexo = Console.ReadLine();

            Console.Write("Peso (kg): ");
            double peso = double.Parse(Console.ReadLine());



            switch (tipo) //Switch para elegir el tipo de mascota a registrar
            {
                case 1: //Caso Perro

                    Console.WriteLine("¿Está vacunado? (true/false)");
                    bool vacunado = bool.Parse(Console.ReadLine());

                    Perro perro = new Perro(
                        id, nombre, especie,
                        raza, sexo, peso, vacunado
                    ); 

                    mascotas.Add(perro);

                    Console.WriteLine("Mascota registrada correctamente");

                    break;



                case 2: //Caso Gato

                    Console.WriteLine("¿Es doméstico? (true/false)");
                    bool domestico = bool.Parse(Console.ReadLine());

                    Gato gato = new Gato(
                        id, nombre, especie,
                        raza, sexo, peso, domestico
                    );

                    mascotas.Add(gato);

                    Console.WriteLine("Mascota registrada correctamente");

                    break;



                case 3: //Caso Loro

                    Console.WriteLine("¿Habla? (true/false)");
                    bool habla = bool.Parse(Console.ReadLine());

                    Loro loro = new Loro(
                        id, nombre, especie,
                        raza, sexo, peso, habla
                    );

                    mascotas.Add(loro);

                    Console.WriteLine("Mascota registrada correctamente");

                    break;



                default: //En caso de poner ninguna de las opciones anteriores

                    Console.WriteLine("Tipo inválido");

                    break;
            }
        } //Fin de la función RegistrarMascota

        static void MostrarLista(List<Mascota> mascotas) //Función para mostrar la lista de mascotas registradas
        {
            Console.Clear(); //Limpiar la consola para mostrar solo la lista de mascotas

            Console.WriteLine("===== Lista de Mascotas =====");

            if (mascotas.Count == 0)
            {
                Console.WriteLine("No has registrado a ninguna mascota");
                return;
            }

            foreach (Mascota mascota in mascotas) //Recorrer la lista de mascotas y mostrar su ID y nombre
            {
                Console.WriteLine($"ID: {mascota.Id} - Nombre: {mascota.Nombre} - Especie: {mascota.Especie}");
            }
        } //Fin de la función MostrarLista

        static void MostrarInformacion(List<Mascota> mascotas) //Función para mostrar la información completa de cada mascota registrada
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("||  Clínica Veterinaria San Patrás  ||");
            Console.WriteLine("======================================");
            Console.WriteLine("\n===== Información del Paciente =====");

            if (mascotas.Count == 0)
            {
                Console.WriteLine("No has registrado a ninguna mascota");
                return;
            }

            foreach (Mascota mascota in mascotas)
            {
                mascota.MostrarInfoBase();
                mascota.HacerRuido();

                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            List<Mascota> mascotas = new List<Mascota>(); //Lista para almacenar las mascotas registradas

            //Variable para almacenar la opción del menú
            int opcion = 0;

            Header();
            do //Uso del do-while para mostrar el menú hasta que el usuario decida salir
            {
                Console.WriteLine("1. Registrar mascota");
                Console.WriteLine("2. Mostrar lista");
                Console.WriteLine("3. Mostrar información");
                Console.WriteLine("4. Salir");
                Console.WriteLine("\nSelecciona una opción:");
                opcion = int.Parse(Console.ReadLine());

                //uso del switch para elegir la opción del menú
                switch (opcion)
                {
                    case 1:
                        RegistrarMascota(mascotas);
                        break;
                    case 2:
                        MostrarLista(mascotas);
                        break;
                    case 3:
                        MostrarInformacion(mascotas);
                        break;
                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        return;
                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
            while (opcion != 4);    
        }
    }
}
