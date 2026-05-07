using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double saldo = 1000.00;
            int retiros = 0;

            Console.WriteLine("===Cajero automatico===");
            Console.WriteLine($"Saldo Disponible: S/{saldo:F2}");

            Console.Write("Monto a retirar (0 para salir): ");
            double monto = double.Parse(Console.ReadLine());

            while (monto != 0)
            {
                if (monto < 0)
                { }
                else if (monto > saldo)
                {
                    Console.WriteLine("error saldo insuficiente- ");
                }
                else
                {
                    saldo = saldo - monto;
                    retiros = retiros + 1;

                    Console.WriteLine($"retiros exitosos. saldo: s/{saldo:F2}");
                }

                Console.Write("monto a retirar (0 para salir): ");
                monto = double.Parse(Console.ReadLine());

            }
            Console.WriteLine("====RESUMEN====");
            Console.WriteLine($"retiros realizados: {retiros}");
            Console.WriteLine($"saldo final: s/{saldo:F2}");
        } } } 
