using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;

namespace DistribuidoraApi.Services
{
    public interface IPedidoVentaService
    {
        Task<List<PedidoVenta>> GetAllAsync();
        Task<PedidoVenta> GetByNumeroAsync(string numero);
        Task<PedidoVenta> CrearAsync(AddPedidoVentaRequestDTO dto);
    }
}
