using System;
using System.Collections.Generic;

namespace PCBuilder
{
    public class PaquetePC : IComponente
    {
        public string Nombre { get; set; }
        public double PresupuestoMax { get; set; }

        private List<IComponente> componentes = new List<IComponente>();

        public PaquetePC(string nombre, double presupuesto)
        {
            Nombre = nombre;
            PresupuestoMax = presupuesto;
        }

        public void Agregar(IComponente componente)
        {
            if (ObtenerPrecio() + componente.ObtenerPrecio() <= PresupuestoMax)
            {
                componentes.Add(componente);
                Console.WriteLine("Agregado");
            }
            else
            {
                Console.WriteLine("Excede presupuesto");
            }
        }

        public void Mostrar()
        {
            Console.WriteLine($"\n===== {Nombre} =====");
            foreach (var c in componentes)
            {
                c.Mostrar();
            }
            Console.WriteLine($"TOTAL: ${ObtenerPrecio()}");
        }

        public double ObtenerPrecio()
        {
            double total = 0;
            foreach (var c in componentes)
                total += c.ObtenerPrecio();
            return total;
        }
    }
}