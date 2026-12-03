using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLClienteRepository : IClienteRepository
    {
        public readonly DistribuidoraDbContext _context;

        public SQLClienteRepository(DistribuidoraDbContext context)
        {
            _context = context;
        }

        //obtener toda la lista
        public async Task<List<Cliente>> GetAllClientesAsync()
        {
            return await _context.Clientes.ToListAsync();
        }

        //obtener un solo objeto por codigo
        public async Task<Cliente> GetClienteByCodigoAsync(string codigoCliente)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.CodigoCliente == codigoCliente);
        }

        //crear un nuevo objeto
        public async Task<Cliente> AddClienteAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        //modificar un objeto en concreto
        public async Task<Cliente> UpdateClienteAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        //eliminar un objeto en concreto
        public async Task DeleteClienteAsync(Cliente cliente)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task<Cliente> GetClienteByNifCifAsync(string nifCif)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.NifCif == nifCif);
        }

        public async Task<bool> DesactivarClienteAsync(string codigoCliente)
        {
            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.CodigoCliente == codigoCliente);
            if (cliente == null)
            {
                return false;
            }

            // Baja lógica: no se elimina el registro
            cliente.Activo = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
