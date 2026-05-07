using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double suma = 0;
            int contador = 0;
            double mayor = 0;
            double menor = double.MaxValue;

            Console.Write("Ingrese nota (-1 para terminar): ");
            double nota = double.Parse(Console.ReadLine());

            // El ciclo continúa mientras no se ingrese el valor centinela
            while (nota != -1)
            {
                // Validar que la nota esté dentro del rango permitido
                if (nota < 0 || nota > 20)
                {
                    Console.WriteLine("Nota inválida. Debe estar entre 0 y 20.");
                }
                else
                {
                    // Solo las notas válidas se suman y se cuentan
                    suma += nota;
                    contador++;

                    // Actualizar mayor y menor
                    if (nota > mayor)
                        mayor = nota;
                    if (nota < menor)
                        menor = nota;
                }

                Console.Write("Ingrese nota (-1 para terminar): ");
                nota = double.Parse(Console.ReadLine());
            }

            // Mostrar resultados
            if (contador > 0)
            {
                double promedio = suma / contador;
                Console.WriteLine("\n== RESULTADOS ==");
                Console.WriteLine($"Cantidad de notas: {contador}");
                Console.WriteLine($"Nota más alta: {mayor}");
                Console.WriteLine($"Nota más baja: {menor}");
                Console.WriteLine($"Promedio: {promedio:F2}");
            }
            else
            {
                Console.WriteLine("No se ingresaron notas válidas.");
            }
        }
    }
    }
