namespace SOLID_Principios.SRP
{
    public class FacturaService
    {
        public void ImprimirFactura(Pedido pedido)
        {
            Console.WriteLine($"Factura impresa para el cliente {pedido.Cliente} con el producto {pedido.Producto}.");
        }
    }
}
