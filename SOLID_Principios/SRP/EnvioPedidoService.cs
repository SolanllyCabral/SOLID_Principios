namespace SOLID_Principios.SRP
{
    public class EnvioPedidoService
    {
        public void EnviarPedido(Pedido pedido, string direccion)
        {
            Console.WriteLine($"Pedido enviado a la dirección {direccion} para el cliente {pedido.Cliente}.");
        }
    }
}
