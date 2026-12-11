namespace DistribuidoraApi.Models.Domain
{
    public enum EstadoPedido
    {
        Borrador,
        Confirmado,
        Completado,   // venta: servido · compra: recibido
        Cancelado
    }
}