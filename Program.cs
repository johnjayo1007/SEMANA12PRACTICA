using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana12Prac
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Libreria l = new Libreria();

            do
            {
                Console.Clear();
                Console.WriteLine("======================================================");
                Console.WriteLine("        BIENVENIDOS AL SISTEMA DE REGISTRO DE LIBROS  ");
                Console.WriteLine("======================================================");
                Console.WriteLine("                  MENU DE OPCIONES                    ");
                Console.WriteLine("======================================================");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("4. Eliminar");
                Console.WriteLine("0. Salir");
                Console.WriteLine("======================================================");

                int opc;

                while (true)
                {
                    Console.Write("Ingrese una Opción: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                        break;
                    else
                        Console.WriteLine("Ingrese una opción válida!\n");
                }

                switch (opc)
                {
                    case 0:
                        return;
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
                }

                while (true)
                {
                    Console.Write("\n¿Desea Continuar (S/N): ");
                    conti = Console.ReadLine().ToLower();
                    if (conti == "s" || conti == "n")
                        break;
                    else
                        Console.WriteLine("Ingrese únicamente 'S' o 'N'\n");
                }

            } while (conti == "s");
        }
    }
}
