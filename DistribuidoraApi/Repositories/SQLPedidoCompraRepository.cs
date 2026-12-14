using DistribuidoraApi.Data;
using DistribuidoraApi.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Repositories
{
    public class SQLPedidoCompraRepository : IPedidoCompraRepository
    {
        private readonly DistribuidoraDbContext _context;
        private const string Prefijo = "PC";

        public SQLPedidoCompraRepository(DistribuidoraDbContext context)
        {
            _context = context;
        }

        // Lista de pedidos con sus líneas (para mostrar totales y nombres)
        public async Task<List<PedidoCompra>> GetAllPedidosCompraAsync()
        {
            return await _context.PedidosCompra
                .Include(p => p.Proveedor)
                .Include(p => p.Lineas).ThenInclude(l => l.Producto)
                .Include(p => p.Impuestos)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();
        }

        // Un pedido completo: cliente, líneas con su producto y desglose de impuestos
        public async Task<string> GetSiguienteNumeroAsync(int ejercicio)
        {
            var prefijo = $"{Prefijo}-{ejercicio}-";
            // Con el número relleno de ceros, el orden alfabético coincide con el numérico
            var ultimoNumero = await _context.PedidosCompra
                .Where(p => p.Numero.StartsWith(prefijo))
                .OrderByDescending(p => p.Numero)
                .Select(p => p.Numero)
                .FirstOrDefaultAsync();

            var siguiente = ultimoNumero == null
                ? 1
                : int.Parse(ultimoNumero.Substring(prefijo.Length)) + 1;

            return $"{prefijo}{siguiente:D6}";   // D6 = 6 dígitos con ceros a la izquierda
        }

        // Añade el pedido al contexto SIN guardar (lo guarda el servicio al final)
        public async Task AddPedidoCompraAsync(PedidoCompra pedido)
        {
            await _context.PedidosCompra.AddAsync(pedido);
        }

        // Guarda todos los cambios pendientes del contexto en una sola transacción
        public async Task GuardarCambiosAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<PedidoCompra?> GetPedidoCompraByNumeroAsync(string numero)
        {
            return await _context.PedidosCompra
                .Include(p => p.Proveedor)
                .Include(p => p.Lineas).ThenInclude(l => l.Producto)
                .Include(p => p.Impuestos)
                .FirstOrDefaultAsync(p => p.Numero == numero);

        }
    }
}
