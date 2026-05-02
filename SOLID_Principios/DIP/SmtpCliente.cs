using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
