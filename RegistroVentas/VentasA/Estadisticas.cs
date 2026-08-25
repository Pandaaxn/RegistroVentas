using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroVentas.VentasA
{
    internal class Estadisticas
    {
        public static void Mostrar(List<Venta> ventas)
        {
            double suma = 0;
            double max = double.MinValue;
            double min = double.MaxValue;

            foreach (var v in ventas)
            {
                suma += v.Monto;
                if (v.Monto > max) max = v.Monto;
                if (v.Monto < min) min = v.Monto;
            }

            double promedio = suma / ventas.Count;

            Console.WriteLine("\n= RESUMEN DE VENTAS =");
            Console.WriteLine($"Total de ventas registradas: {ventas.Count}");
            Console.WriteLine($"Suma acumulada: {suma}");
            Console.WriteLine($"Promedio: {promedio}");
            Console.WriteLine($"Venta más alta: {max}");
            Console.WriteLine($"Venta más baja: {min}");

            Console.WriteLine("\nNombres de vendedores:");
            foreach (var v in ventas)
            {
                Console.WriteLine($"- {v.NombreVendedor}");
            }
        }
    }
}
