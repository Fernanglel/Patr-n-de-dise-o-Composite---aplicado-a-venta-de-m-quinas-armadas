using System;

namespace PCBuilder
{
    public class ComponentePC : IComponente
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public double Precio { get; set; }

        public ComponentePC(string tipo, string nombre, string descripcion, double precio)
        {
            Tipo = tipo;
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
        }

        public void Mostrar()
        {
            Console.WriteLine($"{Tipo} - {Nombre}: {Descripcion} (${Precio})");
        }

        public double ObtenerPrecio()
        {
            return Precio;
        }
    }
}