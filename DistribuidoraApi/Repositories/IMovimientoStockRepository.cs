using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface IMovimientoStockRepository
    {
        Task<List<MovimientoStock>> GetMovimientosByProductoAsync(string codigoProducto);
        Task AddMovimientoAsync(MovimientoStock movimiento);
    }
}
