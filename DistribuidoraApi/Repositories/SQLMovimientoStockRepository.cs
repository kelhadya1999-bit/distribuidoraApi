using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLMovimientoStockRepository : IMovimientoStockRepository
    {
        private readonly DistribuidoraDbContext _dbContext;

        public SQLMovimientoStockRepository(DistribuidoraDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Historial de un producto, del más reciente al más antiguo
        public async Task<List<MovimientoStock>> GetMovimientosByProductoAsync(string codigoProducto)
        {
            return await _dbContext.MovimientosStock
                .Where(m => m.CodigoProducto == codigoProducto)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        // Añadir el movimiento SIN guardar (lo guarda el servicio junto con el resto)
        public async Task AddMovimientoAsync(MovimientoStock movimiento)
        {
            await _dbContext.MovimientosStock.AddAsync(movimiento);
        }
    }
}