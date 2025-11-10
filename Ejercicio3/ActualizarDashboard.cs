using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{

public class ActualizadorDashboard : IPedidoObserver
    {
        public void Actualizar(string estadoPedido)
        {
            Console.WriteLine($"[Dashboard]: Se actualizó el panel de control. Nuevo estado: '{estadoPedido}'.");
            
        }
    }
}

