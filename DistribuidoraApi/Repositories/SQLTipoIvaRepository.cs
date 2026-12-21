using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLTipoIvaRepository : ITipoIvaRepository
    {
        private readonly DistribuidoraDbContext _context;

        public SQLTipoIvaRepository(DistribuidoraDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoIva>> GetAllTipoIvaAsync()
        {
            return await _context.TiposIva.ToListAsync();
        }

        //obtener un solo objeto por codigo iva
        public async Task<TipoIva> GetTipoIvaByCodigoAsync(string codigoIva)
        {
            return await _context.TiposIva.FirstOrDefaultAsync(t => t.CodigoIva == codigoIva);
        }

        //crear un nuevo objeto
        public async Task<TipoIva> AddTipoIvaAsync(TipoIva tipoIva)
        {
            _context.TiposIva.Add(tipoIva);
            await _context.SaveChangesAsync();
            return tipoIva;
        }

        //modificar un objeto en concreto
        public async Task<TipoIva> UpdateTipoIvaAsync(TipoIva tipoIva)
        {
            _context.TiposIva.Update(tipoIva);
            await _context.SaveChangesAsync();
            return tipoIva;
        }

        //eliminar un objeto en concreto
        public async Task DeleteTipoIvaAsync(TipoIva tipoIva)
        {
            _context.TiposIva.Remove(tipoIva);
            await _context.SaveChangesAsync();
        }

        //comprobar si un tipo de iva tiene algunos productos asociados
        public async Task<bool> HasProductosAsync(string codigoIva)
        {
            return await _context.Productos.AnyAsync(p => p.CodigoIva == codigoIva)
                || await _context.LineasPedidoVenta.AnyAsync(l => l.CodigoIva == codigoIva)
                || await _context.LineasPedidoCompra.AnyAsync(l => l.CodigoIva == codigoIva);
        }

    }
}
