using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLUnidadMedidaRepository : IUnidadMedidaRepository
    {
        private readonly DistribuidoraDbContext _dbContext;
        public SQLUnidadMedidaRepository(DistribuidoraDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        //obtener todas las unidades de medida
        public async Task<List<UnidadMedida>> GetAllUnidadesMedidaAsync()
        {
            // Implementación para obtener todas las unidades de medida desde la base de datos
            return await _dbContext.UnidadesMedida.ToListAsync();
        }
        //obtener unidad de medida por codigo unidad
        public async Task<UnidadMedida> GetUnidadMedidaByCodigoAsync(string codigo)
        {
            // Implementación para obtener una unidad de medida por su código desde la base de datos
            return await _dbContext.UnidadesMedida.FirstOrDefaultAsync(u => u.CodigoMedida == codigo);
        }
        //insertar nueva unidad de medida
        public async Task InsertUnidadMedidaAsync(UnidadMedida unidadMedida)
        {
            // Implementación para insertar una nueva unidad de medida en la base de datos
            await _dbContext.UnidadesMedida.AddAsync(unidadMedida);
            await _dbContext.SaveChangesAsync();
        }
        //modificar unidad de medida
        public async Task UpdateUnidadMedidaAsync(UnidadMedida unidadMedida)
        {
            // Implementación para actualizar una unidad de medida en la base de datos
            _dbContext.UnidadesMedida.Update(unidadMedida);
            await _dbContext.SaveChangesAsync();
        }
        //eliminar unidad de medida
        public async Task DeleteUnidadMedidaAsync(string codigo)
        {
            // Implementación para eliminar una unidad de medida de la base de datos
            var unidadMedida = await GetUnidadMedidaByCodigoAsync(codigo);
            if (unidadMedida != null)
            {
                _dbContext.UnidadesMedida.Remove(unidadMedida);
                await _dbContext.SaveChangesAsync();
            }
        }
        // Verifica si una unidad de medida tiene productos asociados
        public async Task<bool> TieneProductosAsync(string codigoMedida)
        {
            return await _dbContext.Productos.AnyAsync(p => p.CodigoMedida == codigoMedida);
        }
    }
}
