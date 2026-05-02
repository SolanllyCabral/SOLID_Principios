using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_Principios.LSP
{
    public class Coche : IVehiculoConMaletero
    {
        public void Conducir()
        {
            Console.WriteLine("Conduciendo coche.");
        }

        public void AbrirMaletero()
        {
            Console.WriteLine("Abriendo maletero del coche.");
        }
    }
}
