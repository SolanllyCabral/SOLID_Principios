namespace SOLID_Principios.ISP
{
    public class Gerente : ITrabajo, IDescanso, IComedor
    {
        public void Trabajar()
        {
            Console.WriteLine("El gerente está gestionando proyectos.");
        }

        public void Descansar()
        {
            Console.WriteLine("El gerente está descansando.");
        }

        public void Comer()
        {
            Console.WriteLine("El gerente está comiendo.");
        }
    }
}
