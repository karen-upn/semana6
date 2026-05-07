using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Random rand = new Random();
                int secreto = rand.Next(1, 51); // Número entre 1 y 50
                int intentos = 0;
                int maxIntentos = 7;
                bool adivinado = false;

                Console.WriteLine("== JUEGO DE ADIVINAR EL NÚMERO ==");
                Console.WriteLine("Tienes 7 intentos para adivinar el número entre 1 y 50.\n");

                while (intentos < maxIntentos && !adivinado)
                {
                    Console.Write($"Intento {intentos + 1}: Ingresa tu número: ");
                    int intento = int.Parse(Console.ReadLine());
                    intentos++;

                    if (intento == secreto)
                    {
                        adivinado = true;
                        Console.WriteLine($"🎉 ¡Correcto! El número secreto era {secreto}. Lo adivinaste en {intentos} intentos.");
                    }
                    else if (intento < secreto)
                    {
                        Console.WriteLine("El número secreto es mayor.");
                    }
                    else
                    {
                        Console.WriteLine("El número secreto es menor.");
                    }
                }

                if (!adivinado)
                {
                    Console.WriteLine($"\n😢 Lo siento, no adivinaste. El número secreto era {secreto}.");
                }
            }
    }
}
