using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace calculadora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.WriteLine("1. sumar");
                Console.WriteLine("2. restar");
                Console.WriteLine("3. multiplicar");
                Console.WriteLine("4. dividir");
                Console.WriteLine("5. salir");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1: sumar(); break;
                    case 2:
                        Console.WriteLine("Ingrese el numero 1");
                        int a = int.Parse(Console.ReadLine());
                        Console.WriteLine("Ingrese el numero 2");
                        int b = int.Parse(Console.ReadLine());

                        restar(a, b); break;
                    case 3: float r = multiplicar();

                        Console.WriteLine("La multiplicacion es: "+r);
                        
                        break;
                    case 4: float d = dividir();
                        
                        Console.WriteLine("La division es: "+d);
                        break;
                    case 5: Console.WriteLine("saliendo..."); break;

                    default:Console.WriteLine("Opcion no valida");break;

                }



                Console.ReadKey();
            } while (opcion != 5);

        }
        static void sumar()
        {

            Console.WriteLine("Ingrese el numero 1");
           int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el numero 2");
           int b = int.Parse(Console.ReadLine());
            Console.WriteLine("El resultado es : " + (a + b));

        }
        static void restar(float a, float b)
        {
            Console.WriteLine("La resta es: "+ (a - b));
        }
        static float multiplicar()
        {
 
            Console.WriteLine("Ingrese el numero 1");
           float a = float.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el numero 2");
           float b = float.Parse(Console.ReadLine());
            float resultado = a * b;
            return resultado;

        }
        static float dividir()
        {
            Console.WriteLine("Ingrese el numero 1");
            float a = float.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el numero 2");
            float b = float.Parse(Console.ReadLine());
            float resultado = a / b;
            return resultado;
        }

    }
}
