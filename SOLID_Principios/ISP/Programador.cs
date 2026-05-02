namespace SOLID_Principios.ISP
{
    public class Programador : ITrabajo, IDescanso, IComedor
    {
        public void Trabajar()
        {
            Console.WriteLine("El programador está escribiendo código.");
        }

        public void Descansar()
        {
            Console.WriteLine("El programador está descansando.");
        }

        public void Comer()
        {
            Console.WriteLine("El programador está comiendo.");
        }
    }
}
