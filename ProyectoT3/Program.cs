using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoT3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libreria l = new Libreria();
            string conti;

            do
            {
                Console.WriteLine("-----------------------------------\n");
                Console.WriteLine("--- Registro y modificacion de Libros ---");
                Console.WriteLine("Opciones: ");
                Console.WriteLine("* 1. Registrar           *");
                Console.WriteLine("* 2. Mostrar             *");
                Console.WriteLine("* 3. Modificar           *");
                Console.WriteLine("* 4. Eliminar            *");

                Console.WriteLine("\n-----------------------------------\n\n");

                int opc;
                while (true)
                {
                    Console.Write("Ingresa una de las opciones: ");
                    if (int.TryParse(Console.ReadLine(), out opc) & opc >= 0 & opc <= 4)
                        break;
                    else Console.WriteLine("Ingrese una opcion valida!");
                }

                switch (opc)
                {
                    case 0: return;
                    case 1:
                        l.Registrar();
                        break;

                    case 2:
                        l.Mostrar();
                        break;

                    case 3:
                        l.Modificar();
                        break;

                    case 4:
                        l.Eliminar();
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                while (true)
                {
                    Console.WriteLine("¿Desea continuar? (S / N)");
                    conti = Console.ReadLine().ToLower();
                    if (conti == "s" || conti == "n") break;
                    else Console.WriteLine("Ingrese solo 's' o 'n'\n");
                }
            }
            while (conti == "s");

        }
    }
}
