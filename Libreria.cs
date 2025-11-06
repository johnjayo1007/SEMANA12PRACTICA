using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana12Prac
{
    internal class Libreria
    {
        string[] Libros = new string[0];
        decimal[] Precios = new decimal[0];
        int posicion = 0;
        public void Registrar()
        {
            string nombreLibro;
            decimal precioLibro;

            while (true)
            {
                Console.Write("\nIngrese el nombre del Libro: ");
                nombreLibro = Console.ReadLine().Trim();

                if (nombreLibro == null || nombreLibro.Trim() == "")
                {
                    continue;
                }
                bool existe = false;
                foreach (string libro in Libros)
                {
                    if (libro != null && libro.Trim().ToLower() == nombreLibro.Trim().ToLower())
                    {
                        existe = true;
                        break;
                    }
                }
                if (existe)
                {
                    continue;
                }
                break;
            }
            while (true)
            {
                Console.Write("Ingrese el precio del libro: ");
                if (decimal.TryParse(Console.ReadLine(), out precioLibro))
                {
                    if (precioLibro > 0 && precioLibro <= 1000)
                        break;
                }

            }

            Array.Resize(ref Libros, Libros.Length + 1);
            Array.Resize(ref Precios, Precios.Length + 1);

            Libros[posicion] = nombreLibro.Trim();
            Precios[posicion] = precioLibro;
            posicion++;

            Console.WriteLine("\nLibros Registrados con exito.");
        }
        public void Mostrar()
        {
            Console.WriteLine();
            Console.Write("Lista de Libros Registrados\n");
            if (Libros.Length == 0)
            {
                return;
            }
            for (int i = 0; i < Libros.Length; i++)
            {
                if (Libros[i] != null && Libros[i].Trim() != "")
                {
                    Console.WriteLine($"Libro {i + 1}: {Libros[i]} ---> Precio: S/{Precios[i]}");
                }
            }
        }
        public void Modificar()
        {
            if (Libros.Length == 0)
            {
                return;
            }

            Console.Write("\nIngrese el nombre del libro que desea modificar: ");
            string nombreBuscar = Console.ReadLine();

            if (nombreBuscar == null || nombreBuscar.Trim() == "")
            {
                return;
            }

            int indice = -1;

            for (int i = 0; i < Libros.Length; i++)
            {
                if (Libros[i] != null && Libros[i].Trim().ToLower() == nombreBuscar.Trim().ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                return;
            }

            string nuevoNombre;
            while (true)
            {
                Console.Write("Ingrese el nuevo nombre del libro: ");
                nuevoNombre = Console.ReadLine();

                if (nuevoNombre == null || nuevoNombre.Trim() == "")
                {
                    continue;
                }

                bool duplicado = false;
                for (int i = 0; i < Libros.Length; i++)
                {
                    if (i != indice && Libros[i] != null && Libros[i].Trim().ToLower() == nuevoNombre.Trim().ToLower())
                    {
                        duplicado = true;
                        break;
                    }
                }

                if (duplicado)
                {
                    continue;
                }

                break;
            }

            decimal nuevoPrecio;
            while (true)
            {
                Console.Write("Ingrese el nuevo precio del libro: ");
                if (decimal.TryParse(Console.ReadLine(), out nuevoPrecio))
                {
                    if (nuevoPrecio > 0 && nuevoPrecio <= 1000)
                        break;
                }

            }

            Libros[indice] = nuevoNombre.Trim();
            Precios[indice] = nuevoPrecio;

            Console.WriteLine("\nLibro modificado correctamente.\n");
        }
        public void Eliminar()
        {
            if (Libros.Length == 0)
            {
                return;
            }

            Console.Write("\nIngrese el nombre del libro que desea eliminar: ");
            string nombreEliminar = Console.ReadLine();

            if (nombreEliminar == null || nombreEliminar.Trim() == "")
            {
                return;
            }

            int indice = -1;

            for (int i = 0; i < Libros.Length; i++)
            {
                if (Libros[i] != null && Libros[i].Trim().ToLower() == nombreEliminar.Trim().ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                return;
            }


            string[] nuevosLibros = new string[Libros.Length - 1];
            decimal[] nuevosPrecios = new decimal[Precios.Length - 1];

            int j = 0;
            for (int i = 0; i < Libros.Length; i++)
            {
                if (i != indice)
                {
                    nuevosLibros[j] = Libros[i];
                    nuevosPrecios[j] = Precios[i];
                    j++;
                }
            }

            Libros = nuevosLibros;
            Precios = nuevosPrecios;
            posicion--;

            Console.WriteLine("\nLibro eliminado correctamente.\n");
        }
    }
}
