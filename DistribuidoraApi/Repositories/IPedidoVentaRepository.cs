using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface IPedidoVentaRepository
    {
        Task<List<PedidoVenta>> GetAllPedidosVentaAsync();
        Task<PedidoVenta?> GetPedidoVentaByNumeroAsync(string numero);
        Task<string> GetSiguienteNumeroAsync(int ejercicio);
        Task AddPedidoVentaAsync(PedidoVenta pedido);
        Task GuardarCambiosAsync();
    }
}
