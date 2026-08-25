using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RegistroVentas.VentasA;

namespace RegistroVentas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Venta> ventas = new List<Venta>();

            Console.Write("¿Cuántas ventas deseas registrar? ");
            int cantidad = int.Parse(Console.ReadLine());

            for (int i = 0; i < cantidad; i++)
            {
                Console.Write("\nNombre del vendedor: ");
                string nombre = Console.ReadLine();

                Console.Write("Monto de la venta: ");
                double monto = double.Parse(Console.ReadLine());

                if (monto < 0)
                {
                    Console.WriteLine("Venta ignorada (monto negativo).");
                    continue;
                }
                if (monto == 0)
                {
                    Console.WriteLine("Captura finalizada anticipadamente.");
                    break;
                }

                Venta venta = new Venta { NombreVendedor = nombre, Monto = monto };
                ventas.Add(venta);

                Console.WriteLine($"→ {venta.Clasificar()}");
            }

            if (ventas.Count > 0)
                Estadisticas.Mostrar(ventas);
            else
                Console.WriteLine("\nNo se registraron ventas válidas.");
        }
    }
}

