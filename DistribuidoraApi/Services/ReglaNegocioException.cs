namespace DistribuidoraApi.Services
{
    public class ReglaNegocioException : Exception
    {
        public int CodigoEstado { get; }

        // Constructor que recibe un mensaje y un código de estado HTTP (por defecto 400)

        public ReglaNegocioException(string mensaje, int codigoEstado = 400) : base(mensaje)
        {
            CodigoEstado = codigoEstado;
        }
    }
}
