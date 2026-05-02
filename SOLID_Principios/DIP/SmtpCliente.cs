namespace SOLID_Principios.DIP
{
    public class SmtpCliente : IClienteCorreo
    {
        public void Enviar(string destino, string mensaje)
        {
            Console.WriteLine($"Correo enviado a {destino} con el mensaje: {mensaje}");
        }
    }
}
