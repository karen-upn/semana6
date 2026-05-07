using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double saldo, meta;
            double tasa = 0.015;
            int meses = 0;

            Console.Write("Depósito inicial: S/ ");
            saldo = double.Parse(Console.ReadLine());

            Console.Write("Meta a alcanzar: S/ ");
            meta = double.Parse(Console.ReadLine());

            Console.WriteLine($"\nMes 0: S/{saldo:F2}");

            // Mientras el saldo sea menor que la meta
            while (saldo < meta)
            {
                saldo = saldo * (1 + tasa);
                meses++;
                Console.WriteLine($"Mes {meses}: S/{saldo:F2}");
            }

            Console.WriteLine($"\nAlcanzará la meta en {meses} meses.");
        }
    }
}
