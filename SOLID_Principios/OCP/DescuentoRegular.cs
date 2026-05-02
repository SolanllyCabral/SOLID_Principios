namespace SOLID_Principios.OCP
{
    public class DescuentoRegular : IDescuento
    {
        public double Calcular(double precio)
        {
            return precio * 0.05;
        }
    }
}
