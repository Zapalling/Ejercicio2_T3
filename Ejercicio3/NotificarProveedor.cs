using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    internal class NotificarProveedor : IPedidoObserver

    {
        public void Actualizar(string estadoPedido)
        {
            Console.WriteLine($"[Proveedor]: Estado interno actualizado a '{estadoPedido}'. Se requiere gestión de stock.");
            
        }
    }
}

