namespace SOLID_Principios.DIP
{
    public interface IClienteCorreo
    {
        void Enviar(string destino, string mensaje);
    }
}
