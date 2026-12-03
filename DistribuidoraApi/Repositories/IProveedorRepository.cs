using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface IProveedorRepository
    {
        Task<List<Proveedor>> GetAllProveedoresAsync();
        Task<Proveedor?> GetProveedorByCodigoAsync(string codigoProveedor);
        Task<Proveedor?> GetProveedorByNifCifAsync(string nifCif);
        Task AddProveedorAsync(Proveedor proveedor);
        Task UpdateProveedorAsync(Proveedor proveedor);
        Task<bool> DesactivarProveedorAsync(string codigoProveedor);
    }
}
