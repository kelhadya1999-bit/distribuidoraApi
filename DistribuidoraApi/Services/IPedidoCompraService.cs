using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;

namespace DistribuidoraApi.Services
{
    public interface IPedidoCompraService
    {
        Task<List<PedidoCompra>> GetAllAsync();
        Task<PedidoCompra> GetByNumeroAsync(string numero);
        Task<PedidoCompra> CrearAsync(AddPedidoCompraRequestDTO dto);
        Task<PedidoCompra> ConfirmarAsync(string numero);
        Task<PedidoCompra> RecibirAsync(string numero);
        Task<PedidoCompra> CancelarAsync(string numero);
    }
}
