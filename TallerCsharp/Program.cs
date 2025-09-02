using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerCsharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje
            Console.WriteLine("bienvenido a C#");

            //--Definir Variables--
            int a, b, producto;

            //Entrada Datos--
            Console.WriteLine("Ingrese Primer Numero");
            //Guardar valor de la consol
            a = int.Parse(Console.ReadLine());
            a= Convert.ToInt32(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine());//Boolean True o Flase

            Console.WriteLine("Ingrese Segundo Numero");
            //Guardar valor de la consol
            b = Convert.ToInt32(Console.ReadLine());
            //b = int.TryParse(Console.ReadLine());//Boolean True o Flase

            //-- Proceso --
            producto = a * b;

            //--Salida Datos --
            Console.WriteLine("El producto es: " + (producto + 2));
            Console.WriteLine($"El producto de {a} * {b} es igual {producto}");
            //Detener pantalla para mostrar el resultado
            Console.ReadKey();
        }
    }
}
