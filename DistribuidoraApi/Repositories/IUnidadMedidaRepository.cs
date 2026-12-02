using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface IUnidadMedidaRepository
    {
        //obtener todas las unidades de medida
        Task<List<UnidadMedida>> GetAllUnidadesMedidaAsync();
        //obtener unidad de medida por codigo unidad
        Task<UnidadMedida> GetUnidadMedidaByCodigoAsync(string codigo);
        //insertar nueva unidad de medida
        Task InsertUnidadMedidaAsync(UnidadMedida unidadMedida);
        //modificar unidad de medida
        Task UpdateUnidadMedidaAsync(UnidadMedida unidadMedida);
        //eliminar unidad de medida
        Task DeleteUnidadMedidaAsync(string codigo);

        Task<bool> TieneProductosAsync(string codigoMedida);
    }
}
