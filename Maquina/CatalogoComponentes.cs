using System.Collections.Generic;

namespace PCBuilder
{
    public static class CatalogoComponentes
    {
        public static Dictionary<string, List<ComponentePC>> ObtenerComponentes(string gama)
        {
            var catalogo = new Dictionary<string, List<ComponentePC>>();

            if (gama == "baja")
            {
                catalogo["CPU"] = new List<ComponentePC>()
                {
                    new ComponentePC("CPU","Intel i3","Básico oficina",3000),
                    new ComponentePC("CPU","AMD Ryzen 3","Equivalente económico",2800)
                };

                catalogo["RAM"] = new List<ComponentePC>()
                {
                    new ComponentePC("RAM","8GB","Básico",1500),
                    new ComponentePC("RAM","12GB","Mejor opción",2000)
                };
            }

            else if (gama == "media")
            {
                catalogo["CPU"] = new List<ComponentePC>()
                {
                    new ComponentePC("CPU","Intel i5","Gaming medio",6000),
                    new ComponentePC("CPU","AMD Ryzen 5","Equivalente AMD",5800)
                };

                catalogo["RAM"] = new List<ComponentePC>()
                {
                    new ComponentePC("RAM","16GB","Recomendado",3000),
                    new ComponentePC("RAM","32GB","Alto rendimiento",6000)
                };
            }

            else if (gama == "alta")
            {
                catalogo["CPU"] = new List<ComponentePC>()
                {
                    new ComponentePC("CPU","Intel i7/i9","Alto rendimiento",12000),
                    new ComponentePC("CPU","AMD Ryzen 7/9","Equivalente AMD",11500)
                };

                catalogo["RAM"] = new List<ComponentePC>()
                {
                    new ComponentePC("RAM","32GB","Gaming extremo",6000),
                    new ComponentePC("RAM","64GB","Profesional",12000)
                };
            }

            // Puedes agregar más categorías igual:
            catalogo["Disco"] = new List<ComponentePC>()
            {
                new ComponentePC("Disco","SSD 512GB","Rápido",2000),
                new ComponentePC("Disco","SSD 1TB","Mayor capacidad",3500)
            };

            catalogo["Fuente"] = new List<ComponentePC>()
            {
                new ComponentePC("Fuente","500W","Básica",1000),
                new ComponentePC("Fuente","750W","Alta eficiencia",2000)
            };

            return catalogo;
        }
    }
}