using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;

namespace DistribuidoraApi.Services
{
    public interface IPedidoVentaService
    {
        Task<List<PedidoVenta>> GetAllAsync();
        Task<PedidoVenta> GetByNumeroAsync(string numero);
        Task<PedidoVenta> CrearAsync(AddPedidoVentaRequestDTO dto);
        Task<PedidoVenta> ConfirmarAsync(string numero);
        Task<PedidoVenta> ServirAsync(string numero);
        Task<PedidoVenta> CancelarAsync(string numero);
    }
}
