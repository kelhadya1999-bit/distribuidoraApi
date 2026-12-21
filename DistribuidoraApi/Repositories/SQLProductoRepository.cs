using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLProductoRepository : IProductoRepository
    {
        //inyectar la clase con DistribuidoraDbContext para poder acceder a la base de datos
        private readonly DistribuidoraDbContext _dbContext;
        public SQLProductoRepository(DistribuidoraDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Producto>> GetAllProductsAsync()
        {
            return await _dbContext.Productos.ToListAsync();
        }

        public async Task<Producto> GetProductByCodigoAsync(string codigoProducto)
        {
            return await _dbContext.Productos.FirstOrDefaultAsync(p => p.CodigoProducto == codigoProducto);
        }

        public async Task<Producto> AddProductAsync(Producto producto)
        {
            _dbContext.Productos.Add(producto);
            await _dbContext.SaveChangesAsync();
            return producto;
        }

        public async Task<Producto> UpdateProductAsync(Producto producto)
        {
            _dbContext.Productos.Update(producto);
            await _dbContext.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> DeleteProductAsync(string codigoProducto)
        {
            var producto = await _dbContext.Productos.FirstOrDefaultAsync(p => p.CodigoProducto == codigoProducto);
            if (producto == null)
            {
                return false;
            }

            //no se elimina el registro, solo se marca como inactivo
            producto.Activo = false;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<(List<Producto> Items, int TotalRegistros)> GetProductosAsync(ProductoQueryParameters parametros)
        {
            // La consulta se va construyendo; NO se ejecuta hasta CountAsync / ToListAsync
            var query = _dbContext.Productos.AsQueryable();

            // ── Filtros ──
            if (parametros.SoloActivos)
            {
                query = query.Where(p => p.Activo);
            }

            if (!string.IsNullOrWhiteSpace(parametros.Buscar))
            {
                var texto = parametros.Buscar.Trim();
                query = query.Where(p => p.CodigoProducto.Contains(texto) || p.Nombre.Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(parametros.CodigoCategoria))
            {
                var categoria = parametros.CodigoCategoria.Trim().ToUpperInvariant();
                query = query.Where(p => p.CodigoCategoria == categoria);
            }

            if (parametros.BajoMinimos)
            {
                query = query.Where(p => p.StockActual < p.StockMinimo);
            }

            // ── Total ANTES de paginar (para saber cuántas páginas hay) ──
            var totalRegistros = await query.CountAsync();

            // ── Ordenación ──
            query = parametros.OrdenarPor?.Trim().ToLowerInvariant() switch
            {
                "nombre" => parametros.Ascendente ? query.OrderBy(p => p.Nombre) : query.OrderByDescending(p => p.Nombre),
                "precio" => parametros.Ascendente ? query.OrderBy(p => p.PrecioVenta) : query.OrderByDescending(p => p.PrecioVenta),
                "stock" => parametros.Ascendente ? query.OrderBy(p => p.StockActual) : query.OrderByDescending(p => p.StockActual),
                _ => parametros.Ascendente ? query.OrderBy(p => p.CodigoProducto) : query.OrderByDescending(p => p.CodigoProducto)
            };

            // ── Paginación ──
            var items = await query
                .Skip((parametros.Pagina - 1) * parametros.TamanoPagina)
                .Take(parametros.TamanoPagina)
                .ToListAsync();

            return (items, totalRegistros);
        }
    }
}
