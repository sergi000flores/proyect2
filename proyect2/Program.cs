using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyect2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] calificaciones = new int[0]; // arreglo vacío al inicio
            int cantidad = 0;

            Console.WriteLine("=== Registro de calificaciones ===");
            Console.WriteLine("Ingrese calificaciones (escriba 1 para terminar):");

            while (true)
            {
                Console.Write("Calificación: ");
                double cal = Convert.ToDouble(Console.ReadLine());

                if (cal == 1)
                    break;

                // Aumentar el tamaño del arreglo dinámicamente
                Array.Resize(ref calificaciones, cantidad + 1);
                calificaciones[cantidad] = (int)cal;
                cantidad++;
            }
           

            // Calcular promedio
            if (cantidad > 0)
            {
                int suma = 0;
                for (int i = 0; i < cantidad; i++)
                    suma += calificaciones[i];

                int promedio = suma / cantidad;
                Console.WriteLine($"\nSe registraron {cantidad} calificaciones.");
                Console.WriteLine($"El promedio es: {promedio}");
            }
            else
            {
                Console.WriteLine("No se ingresaron calificaciones.");
            }
Console.ReadKey();
        } 
    }
}
