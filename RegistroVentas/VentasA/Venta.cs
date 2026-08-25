using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroVentas.VentasA
{
    internal class Venta
    {
        public string NombreVendedor { get; set; }
        public double Monto { get; set; }

        public string Clasificar()
        {
            if (Monto < 1000)
                return "Venta Baja";
            else if (Monto < 5000)
                return "Venta Media";
            else
                return "Venta Alta";
        }
    }
}