using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int stock = 500;
            int totalVendido = 0;

            Console.Write("Unidades vendidas (0 para salir): ");
            int venta = int.Parse(Console.ReadLine());

            // El ciclo continúa mientras no se ingrese el valor centinela 0
            while (venta != 0)
            {
                // Validar que la venta no sea negativa
                if (venta < 0)
                {
                    Console.WriteLine("Error: cantidad no puede ser negativa.");
                }
                // Validar que exista stock suficiente
                else if (venta > stock)
                {
                    Console.WriteLine($"Error: stock insuficiente. Quedan {stock} unidades.");
                }
                else
                {
                    // Procesar la venta
                    stock -= venta;
                    totalVendido += venta;
                    Console.WriteLine($"Venta registrada. Stock restante: {stock}");
                }

                Console.Write("\nUnidades vendidas (0 para salir): ");
                venta = int.Parse(Console.ReadLine());
            }

            // Mostrar resultados finales
            Console.WriteLine("\n== RESUMEN ==");
            Console.WriteLine($"Stock restante: {stock}");
            Console.WriteLine($"Total vendido: {totalVendido}");
        }
    }
}
