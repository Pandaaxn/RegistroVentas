using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroVentas.VentasA
{
    internal class Vendedor
    {
        public string Nombre { get; set; }

        public Vendedor(string nombre)
        {
            Nombre = nombre;
        }
    }
}
