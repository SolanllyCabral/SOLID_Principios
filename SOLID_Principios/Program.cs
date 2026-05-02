using System;
using SOLID_Principios.SRP;
using SOLID_Principios.OCP;
using SOLID_Principios.LSP;
using SOLID_Principios.ISP;
using SOLID_Principios.DIP;

namespace SOLID_Principios
{
    class Program
    {
        static void Main(string[] args)
        {
            DemostrarSRP();
            DemostrarOCP();
            DemostrarLSP();
            DemostrarISP();
            DemostrarDIP();
        }

        static void DemostrarSRP()
        {
            Console.WriteLine("Principio de Responsabilidad Única");

            Pedido pedido = new Pedido("María", "Laptop");

            PedidoService pedidoService = new PedidoService();
            pedidoService.CrearPedido(pedido);

            EnvioPedidoService envioPedidoService = new EnvioPedidoService();
            envioPedidoService.EnviarPedido(pedido, "La Vega, Constanza, Calle Sanchez");

            FacturaService facturaService = new FacturaService();
            facturaService.ImprimirFactura(pedido);
        }

        static void DemostrarOCP()
        {
            Console.WriteLine("\nPrincipio de Abierto/Cerrado");

            CalculadoraDeDescuentos calculadora = new CalculadoraDeDescuentos();

            double precio = 1000;

            IDescuento descuentoRegular = new DescuentoRegular();
            IDescuento descuentoPremium = new DescuentoPremium();

            Console.WriteLine($"Descuento regular: {calculadora.CalcularDescuento(precio, descuentoRegular)}");
            Console.WriteLine($"Descuento premium: {calculadora.CalcularDescuento(precio, descuentoPremium)}");

        }

        static void DemostrarLSP()
        {
            Console.WriteLine("\nPrincipio de Sustitución de Liskov ");

            IVehiculo bicicleta = new Bicicleta();
            bicicleta.Conducir();

            IVehiculoConMaletero coche = new Coche();
            coche.Conducir();
            coche.AbrirMaletero();
        }

        static void DemostrarISP()
        {
            Console.WriteLine("\nPrincipio de Segregación de Interfaces");

            Programador programador = new Programador();
            programador.Trabajar();
            programador.Descansar();
            programador.Comer();

            Gerente gerente = new Gerente();
            gerente.Trabajar();
            gerente.Descansar();
            gerente.Comer();
        }

        static void DemostrarDIP()
        {
            Console.WriteLine("\nPrincipio de Inversión de Dependencias");

            IClienteCorreo smtpCliente = new SmtpCliente();
            EnvioDeCorreo envioDeCorreo = new EnvioDeCorreo(smtpCliente);

            envioDeCorreo.EnviarCorreo("nayelyt3030@gmail.com", "Hola, este es un mensaje de prueba.");
        }
    }
}
