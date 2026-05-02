namespace SOLID_Principios.OCP
{
    public class DescuentoPremium : IDescuento
    {
        public double Calcular(double precio)
        {
            return precio * 0.10;
        }
    }
}
