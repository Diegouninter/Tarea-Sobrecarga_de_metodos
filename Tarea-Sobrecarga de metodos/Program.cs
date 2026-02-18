using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Sobrecarga_de_metodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculadora calc = new Calculadora();
            int a, b, c, d;
            switch (Menu())
            {
                case 1:
                    Console.WriteLine("Ingrese el primer numero");
                    a = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo numero");
                    b = int.Parse(Console.ReadLine());
                    Console.WriteLine("La suma es: " + calc.Sumar(a, b));
                    break;
                case 2:
                    Console.WriteLine("Ingrese el primer numero");
                    a = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo numero");
                    b = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese el tercer numero");
                    c = int.Parse(Console.ReadLine());
                    Console.WriteLine("La suma es: " + calc.Sumar(a, b, c));
                    break;
                case 3:
                    Console.WriteLine("Ingrese el primer numero");
                    a = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese el segundo numero");
                    b = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese el tercer numero");
                    c = int.Parse(Console.ReadLine());
                    Console.WriteLine("Ingrese el cuarto numero");
                    d = int.Parse(Console.ReadLine());
                    Console.WriteLine("La suma es: " + calc.Sumar(a, b, c, d));
                    break;
                case 4:
                        Console.WriteLine("Saliendo del programa...");
                break;
                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }
        }

        static int Menu()
        {
            Console.WriteLine("----------------------Menu------------------------");
            Console.WriteLine("Seleccione la cantidad de numeros a sumar");
            Console.WriteLine("1. Sumar dos numeros");
            Console.WriteLine("2. Sumar tres numeros");
            Console.WriteLine("3. Sumar cuatro numeros");
            Console.WriteLine("4. Salir");
            Console.WriteLine("-----------------------------------------------");
            int opcion = Convert.ToInt32(Console.ReadLine());
            return opcion;
        }
    
    }
    
}
