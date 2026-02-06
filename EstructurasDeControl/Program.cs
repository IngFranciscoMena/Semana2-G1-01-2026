using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstructurasDeControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //llamamos al método EstructurasDeControl
            //EstructuraDeControlIf();
            //EstructuraDeControlSwitch();
            //Ejercicio3();

            PracticaSemana3();

        }

        static void PracticaSemana3()
        {
            // Solictar la nota del estudiante

            // try-catch => try-except

            Console.WriteLine("Ingrese la calificación del estudiante (0-10):");

            bool esUnNumero = int.TryParse(Console.ReadLine(), out int calificacion); // TryParse

            if ( esUnNumero )
            {
                if (calificacion >= 0 && calificacion <= 10) // delimitar el rango de las notas ingresadas.
                {
                    string categoria = string.Empty;

                    // switch para determinar la calificación cualitativa
                    switch (calificacion)
                        {
                            case 0:
                            case 1:
                            case 2:
                            case 3:
                            case 4:
                            case 5:
                            case 6:
                                Console.WriteLine("Reprobado");
                                Console.WriteLine("Calificación: Reprobado");
                                break;
                            case 7:
                            case 8:
                                Console.WriteLine("Aprobado");
                                Console.WriteLine("Calificación: Muy Bueno");
                                break;
                            case 9:
                            case 10:
                                Console.WriteLine("Aprobado");
                                Console.WriteLine("Calificación: Excelente");
                                break;
                            default:
                                Console.WriteLine("Nota inválida");
                                break;
                        }
                }
                else
                {
                    Console.WriteLine("Nota inválida");
                }
            }
            else
            {
                Console.WriteLine("Error: Debe ingresar un número válido.");
                return; // salir del método
            }

        }



        static void Ejercicio3()
        {
            int calificacion = 59;

            if (calificacion >= 60)
            {
                Console.WriteLine("El estudiante ha aprobado el examen.");
            }
            else
            {
                Console.WriteLine("El estudiante no aprobó. Debe estudiar más.");
            }
        }

        // método estático vacío
        static void EstructuraDeControlIf()
        {
            // estructura If

            bool condicion = false;
            bool condicion2 = true;

            if (condicion) // operadores lógicos: and &, or |, not !
            {
                // mostrar un msj
                Console.WriteLine("La condición 1 es verdadera.");
            }
            else if (!condicion2)
            {
                Console.WriteLine("La condición 2 es verdadera.");
            }
            else // se ejecuta cuando ninguna de las expresiones anteriores es verdadera
            {
                Console.WriteLine("Ninguna de las condiciones anteriores es verdadera");
            }
        }

        static void EstructuraDeControlSwitch()
        {
            // solicitar al usuario que seleccione una opción

            Console.WriteLine("Seleccione una de las siguientes opciones");
            Console.WriteLine("1. Sumar dos números");
            Console.WriteLine("2. Multiplicar dos números");

            int opcion = int.Parse(Console.ReadLine());

            // crear la estructura swtich
            switch (opcion)
            {
                case 1:
                    Console.WriteLine("La suma de 2 más 2 es: 4");
                    break;
                case 2:
                    Console.WriteLine("El producto de 2 por 2 es: 4");
                    break;
                default:
                    Console.WriteLine("La opción ingresada es incorrecta.");
                    break;
            }


        }
    }
}
