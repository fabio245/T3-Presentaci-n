using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoT3
{
    internal class Libreria
    {
        private string[] nombres = new string[0];
        private double[] precios = new double[0];

        public void Registrar()
        {
            Console.Write("Nombre del libro: ");
            string nombre = Console.ReadLine();

            if (nombre == "")
            {
                Console.WriteLine("No se permite nombre vacío.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    Console.WriteLine("Ese libro ya está registrado.");
                    return;
                }
            }

            Console.Write("Precio: ");
            double precio;
            if (!double.TryParse(Console.ReadLine(), out precio))
            {
                Console.WriteLine("Debe ingresar un número.");
                return;
            }

            if (precio < 0 || precio > 1000)
            {
                Console.WriteLine("El precio debe estar entre 0 y 1000.");
                return;
            }

            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;

            Console.WriteLine("Libro registrado.\n");
        }

        public void Mostrar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.\n");
                return;
            }

            Console.WriteLine("\nLISTA DE LIBROS:");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + nombres[i] + " - S/. " + precios[i]);
            }
            Console.WriteLine();
        }

        public void Modificar()
        {
            Console.Write("Nombre del libro a modificar: ");
            string nombre = Console.ReadLine();

            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
            {
                Console.WriteLine("Ese libro no existe.\n");
                return;
            }

            Console.Write("Nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            Console.Write("Nuevo precio: ");
            double nuevoPrecio;
            if (!double.TryParse(Console.ReadLine(), out nuevoPrecio))
            {
                Console.WriteLine("Debe ingresar número.");
                return;
            }

            nombres[pos] = nuevoNombre;
            precios[pos] = nuevoPrecio;

            Console.WriteLine("Libro modificado.\n");
        }

        public void Eliminar()
        {
            Console.Write("Nombre del libro a eliminar: ");
            string nombre = Console.ReadLine();

            int pos = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
            {
                Console.WriteLine("Ese libro no existe.\n");
                return;
            }

            for (int i = pos; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);

            Console.WriteLine("Libro eliminado.\n");
        }

       }
}
