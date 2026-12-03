
using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Repositories
{
    public interface IClienteRepository
    {
        //obtener Toda la lista
        Task<List<Cliente>> GetAllClientesAsync();

        //obtener un solo objeto por id
        Task<Cliente> GetClienteByCodigoAsync(string codigoCliente);

        //crear un nuevo objeto
        Task<Cliente> AddClienteAsync(Cliente cliente);

        //modificar un objeto en concreto
        Task<Cliente> UpdateClienteAsync(Cliente cliente);

        //eliminar un objeto en concreto
        Task DeleteClienteAsync(Cliente cliente);

        Task<Cliente> GetClienteByNifCifAsync(string nifCif);

        Task<bool> DesactivarClienteAsync(string codigoCliente);
    }
}
