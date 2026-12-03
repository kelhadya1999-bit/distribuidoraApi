using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLProveedorRepository : IProveedorRepository
    {
        private readonly DistribuidoraDbContext _dbContext;

        public SQLProveedorRepository(DistribuidoraDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Proveedor>> GetAllProveedoresAsync()
        {
            return await _dbContext.Proveedores.ToListAsync();
        }

        public async Task<Proveedor?> GetProveedorByCodigoAsync(string codigoProveedor)
        {
            return await _dbContext.Proveedores.FirstOrDefaultAsync(p => p.CodigoProveedor == codigoProveedor);
        }

        public async Task<Proveedor?> GetProveedorByNifCifAsync(string nifCif)
        {
            return await _dbContext.Proveedores.FirstOrDefaultAsync(p => p.NifCif == nifCif);
        }

        public async Task AddProveedorAsync(Proveedor proveedor)
        {
            await _dbContext.Proveedores.AddAsync(proveedor);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateProveedorAsync(Proveedor proveedor)
        {
            // El proveedor ya está siendo seguido por el DbContext: basta con guardar
            await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> DesactivarProveedorAsync(string codigoProveedor)
        {
            var proveedor = await _dbContext.Proveedores.FirstOrDefaultAsync(p => p.CodigoProveedor == codigoProveedor);
            if (proveedor == null)
            {
                return false;
            }

            // Baja lógica: no se elimina el registro
            proveedor.Activo = false;
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}