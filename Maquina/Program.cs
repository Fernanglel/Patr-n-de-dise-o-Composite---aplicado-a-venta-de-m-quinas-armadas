using System;
using System.Collections.Generic;

namespace PCBuilder
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Selecciona gama:");
            Console.WriteLine("1. Baja");
            Console.WriteLine("2. Media");
            Console.WriteLine("3. Alta");

            int op = int.Parse(Console.ReadLine());

            string gama = op == 1 ? "baja" : op == 2 ? "media" : "alta";

            double presupuesto = op == 1 ? 10000 : op == 2 ? 20000 : 999999;

            PaquetePC pc = new PaquetePC("PC " + gama.ToUpper(), presupuesto);

            var catalogo = CatalogoComponentes.ObtenerComponentes(gama);

            foreach (var categoria in catalogo)
            {
                Console.WriteLine($"\nSelecciona {categoria.Key}:");

                for (int i = 0; i < categoria.Value.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    categoria.Value[i].Mostrar();
                }

                int eleccion = int.Parse(Console.ReadLine());

                pc.Agregar(categoria.Value[eleccion - 1]);
            }

            pc.Mostrar();
        }
    }
}