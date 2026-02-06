using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bucles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BucleFor();
            //Console.WriteLine(new string('-', 10));
            //BucleForEach();
            //Console.WriteLine(new string('-', 10));
            //BucleWhile();
            //Console.WriteLine(new string('-', 10));
            //BucleDoWhile();

            ClasificacionClima();
        }

        /**
        Ejercicio 2: Estructura Switch-Case
        Imagina que estás creando un programa que clasifica el clima en diferentes categorías
        según la temperatura.Utiliza una estructura switch-case para imprimir un mensaje
        relacionado con la categoría del clima según la temperatura proporcionada.
        **/

        static void ClasificacionClima()
        {
            Console.WriteLine("Ingresa el valor de una temperatura en grados Celsius: ");
            
            if(double.TryParse(Console.ReadLine(), out double temperatura)){

                /** 1. Categoria Frio de menos infinito a 0 grados Celsius
                    2. Categoria Templado de 1 a 20 grados Celsius
                    3. Categoria Calido de 21 a 35 grados Celsius
                    4. Categoria Muy Calido de 36 a mas infinito grados Celsius
                 **/

                switch (temperatura)
                {
                    // expresiones
                    case double t when t <= 0:
                        Console.WriteLine("Clima: Frio");
                        break;
                    case double t when t >= 1 && t <= 20:
                        Console.WriteLine("Clima: Templado");
                        break;
                    case double t when t >= 21 && t <= 35:
                        Console.WriteLine("Clima: Calido");
                        break;
                    case double t when t >= 36:
                        Console.WriteLine("Clima: Muy Calido");
                        break;
                    default:
                        Console.WriteLine("Valor de temperatura inválido.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Valor de temperatura inválido.");
            }
        }

        static void BucleFor()
        {
            // Bucle For

            // Python: for i in range(1,11,2):
            for (int i = 1; i <= 10; i+=2) // operadores de incremento y decremeto
            {
                Console.WriteLine("Iteración número: " + i); // 0-9
            }
        }

        static void BucleForEach()
        {
            // Bucle ForEach
            string[] nombres = { "Maria", "Carlos", "Miguel", "Juan", "Nicole" };// arreglo de tipo string que almacene nombres
            
            // Python: for nombre in nombres:
            foreach (string nombre in nombres)
            {
                Console.WriteLine(nombre);
            }
            Console.WriteLine(new string('-', 10) + "\nBucle For\n");

            //// como hacerlo con un bucle for
            //for (int i = 0; i < nombres.Length; i++) // i < 5
            //{
            //    Console.WriteLine(nombres[i]);
            //}
        }

        static void BucleWhile()
        {
            bool condicion = true;
            int cntr = 0;

            while (condicion)
            {
                if (condicion)
                {
                    condicion = false;
                }

                cntr++; // operador de incremento
            }

            Console.WriteLine(cntr);
        }

        static void BucleDoWhile()
        {
            // inicializar una variable booleana
            bool finalizar = false;

            do
            {
                // mostrar opciones al usuario
                Console.WriteLine("Seleccione una opción: ");
                Console.WriteLine("1. Saludar\n2. Salir");

                if (int.TryParse(Console.ReadLine(), out int opcion)) // 
                {
                    // switch para evaluar la opción seleccionada
                    switch (opcion)
                    {
                        case 1:
                            Console.WriteLine("Hola bienvenido a Programación 1");
                            break;
                        case 2:
                            Console.WriteLine("Un gusto, hasta la próxima!");
                            finalizar = true;
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }
            } while (!finalizar); // mientras no se desee finalizar el bucle: while (not(!) finalizar)

            Console.WriteLine("Finalización del Bucle Do While");
        }
    }
}
