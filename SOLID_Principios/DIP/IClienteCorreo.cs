using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principios.DIP
{
    public interface IClienteCorreo
    {
        void Enviar(string destino, string mensaje);
    }
}
