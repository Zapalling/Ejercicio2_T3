using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    internal class NotificadorCliente : IPedidoObserver
    {
        

        public void Actualizar(string estadoPedido)
        {
            Console.WriteLine($"[Cliente]: Notificación enviada al cliente. Su pedido está ahora '{estadoPedido}'.");
            
        }
    }

}
