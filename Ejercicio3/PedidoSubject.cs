using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{

public class PedidoSubject
    {
        private List<IPedidoObserver> _observers = new List<IPedidoObserver>();
        private string _estado;

        public string Estado
        {
            get { return _estado; }
            set
            {
                if (_estado != value)
                {
                    _estado = value;
                    Console.WriteLine($"\n--- El Pedido ha cambiado de estado: {_estado} ---");
                    NotificarObservadores();
                }
            }
        }

        public void Adjuntar(IPedidoObserver observer)
        {
            _observers.Add(observer);
            Console.WriteLine($"{observer.GetType().Name} ha sido adjuntado.");
        }

        public void Desvincular(IPedidoObserver observer)
        {
            _observers.Remove(observer);
            Console.WriteLine($"{observer.GetType().Name} ha sido desvinculado.");
        }

        private void NotificarObservadores()
        {
            foreach (var observer in _observers)
            {
                observer.Actualizar(_estado);
            }
        }
    }

}
