using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface ITipoIvaRepository
    {
        //obtener Toda la lisa
        Task<List<TipoIva>> GetAllTipoIvaAsync();

        //obtener un solo objeto por codigo 
        Task<TipoIva> GetTipoIvaByCodigoAsync(string codigoIva);

        //crear un nuevo objeto
        Task<TipoIva> AddTipoIvaAsync(TipoIva tipoIva);

        //modificar un ubjeto en concreto
        Task<TipoIva> UpdateTipoIvaAsync(TipoIva tipoIva);

        //eliminar un objeto en concreto
        Task DeleteTipoIvaAsync(TipoIva tipoIva);

        //comprobar si un tipo de iva tiene algunos productos asociados
        Task<bool> HasProductosAsync(string codigoIva);

    }
}
