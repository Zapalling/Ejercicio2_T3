
using Ejercicio3;
// Program.cs
using System;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Crear el Sujeto (el Pedido)
        var pedido = new PedidoSubject();

        // 2. Crear los Observadores
        var cliente = new NotificadorCliente();
        var proveedor = new NotificarProveedor();
        var dashboard = new ActualizadorDashboard();

        // 3. Adjuntar los Observadores al Sujeto
        pedido.Adjuntar(cliente);
        pedido.Adjuntar(proveedor);
        pedido.Adjuntar(dashboard);

        Console.WriteLine("\n=======================================");

        // El cambio de estado en el Pedido (Sujeto) notifica automáticamente a todos los Observadores
        pedido.Estado = "Validado";

        Console.WriteLine("\n=======================================");

        pedido.Estado = "En Ruta";

        Console.WriteLine("\n=======================================");

        pedido.Estado = "Entregado";
    }
}

