namespace SOLID_Principios.SRP
{
    public class PedidoService
    {
        public void CrearPedido(Pedido pedido)
        {
            Console.WriteLine($"Pedido creado para el cliente {pedido.Cliente} con el producto {pedido.Producto}.");
        }
    }
}
