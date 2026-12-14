using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface IPedidoCompraRepository
    {
        Task<List<PedidoCompra>> GetAllPedidosCompraAsync();
        Task<PedidoCompra?> GetPedidoCompraByNumeroAsync(string numero);
        Task<string> GetSiguienteNumeroAsync(int ejercicio);
        Task AddPedidoCompraAsync(PedidoCompra pedido);
        Task GuardarCambiosAsync();
    }
}
