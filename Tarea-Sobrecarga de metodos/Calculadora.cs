using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea_Sobrecarga_de_metodos
{
    internal class Calculadora
    {
        public int Sumar(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Sumar(int num1, int num2, int num3)
        {
            return num1 + num2 + num3;
        }

        public int Sumar(int num1, int num2, int num3, int num4)
        {
            return num1 + num2 + num3 + num4;
        }
        public void LeeryMostrar()
        {
            {
                Console.WriteLine("------------------Suma de dos numeros-----------------");

                Console.WriteLine("Ingrese el primer número:");
                int num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el segundo número:");
                int num2 = int.Parse(Console.ReadLine());
                Console.WriteLine("Resultado: " + Sumar(num1, num2));
            }
            {
                Console.WriteLine("------------------Suma de tres numeros-----------------");

                Console.WriteLine("Ingrese el primer número:");
                int num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el segundo número:");
                int num2 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el tercer número:");
                int num3 = int.Parse(Console.ReadLine());
                Console.WriteLine("Resultado: " + Sumar(num1, num2, num3));
            }
            {
                Console.WriteLine("------------------Suma de cuatro numeros-----------------");

                Console.WriteLine("Ingrese el primer número:");
                int num1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el segundo número:");
                int num2 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el tercer número:");
                int num3 = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingrese el cuarto número:");
                int num4 = int.Parse(Console.ReadLine());
                Console.WriteLine("Resultado: " + Sumar(num1, num2, num3, num4));
            }
            
        }
    }
}
