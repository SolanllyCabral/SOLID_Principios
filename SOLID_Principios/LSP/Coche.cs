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
