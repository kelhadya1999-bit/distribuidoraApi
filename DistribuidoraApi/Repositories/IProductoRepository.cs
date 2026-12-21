using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
namespace DistribuidoraApi.Repositories
{
    public interface IProductoRepository
    {
        Task<List<Producto>> GetAllProductsAsync();

        Task<Producto> GetProductByCodigoAsync(string codigoProducto);

        Task<Producto> AddProductAsync(Producto producto);

        Task<Producto> UpdateProductAsync(Producto producto);

        Task<bool> DeleteProductAsync(string codigoProducto);

        Task<(List<Producto> Items, int TotalRegistros)> GetProductosAsync(ProductoQueryParameters parametros);
    }
}
