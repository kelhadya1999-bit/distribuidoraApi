using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Services
{
    public class PedidoCompraService : IPedidoCompraService
    {
        private readonly IPedidoCompraRepository _pedidoCompraRepository;
        private readonly IProveedorRepository _proveedorRepository;
        private readonly IProductoRepository _productoRepository;
        private readonly ITipoIvaRepository _tipoIvaRepository;
        private readonly IMovimientoStockRepository _movimientoStockRepository;

        public PedidoCompraService(
            IPedidoCompraRepository pedidoCompraRepository,
            IProveedorRepository proveedorRepository,
            IProductoRepository productoRepository,
            ITipoIvaRepository tipoIvaRepository,
            IMovimientoStockRepository movimientoStockRepository)
        {
            _pedidoCompraRepository = pedidoCompraRepository;
            _proveedorRepository = proveedorRepository;
            _productoRepository = productoRepository;
            _tipoIvaRepository = tipoIvaRepository;
            _movimientoStockRepository = movimientoStockRepository;
        }

        // Obtener todos los pedidos de compra
        public async Task<List<PedidoCompra>> GetAllAsync()
        {
            return await _pedidoCompraRepository.GetAllPedidosCompraAsync();
        }

        // Obtener un pedido de compra por número
        public async Task<PedidoCompra> GetByNumeroAsync(string numero)
        {
            var numeroPedido = numero.Trim().ToUpperInvariant();

            var pedido = await _pedidoCompraRepository.GetPedidoCompraByNumeroAsync(numeroPedido);
            if (pedido == null)
            {
                throw new ReglaNegocioException($"No existe ningún pedido de compra con el número '{numeroPedido}'.", 404);
            }

            return pedido;
        }

        // Crear un pedido de compra en Borrador (no mueve stock)
        public async Task<PedidoCompra> CrearAsync(AddPedidoCompraRequestDTO dto)
        {
            // ── Proveedor: debe existir y estar activo ──
            var codigoProveedor = dto.CodigoProveedor.Trim().ToUpperInvariant();

            var proveedor = await _proveedorRepository.GetProveedorByCodigoAsync(codigoProveedor);
            if (proveedor == null)
            {
                throw new ReglaNegocioException($"El proveedor '{codigoProveedor}' no existe.", 400);
            }
            if (!proveedor.Activo)
            {
                throw new ReglaNegocioException($"El proveedor '{codigoProveedor}' está dado de baja.", 400);
            }

            // ── Cabecera ──
            var fecha = (dto.Fecha ?? DateTime.Today).Date;

            var pedido = new PedidoCompra
            {
                Id = Guid.NewGuid(),
                Fecha = fecha,
                Estado = EstadoPedido.Borrador,
                CodigoProveedor = proveedor.CodigoProveedor,
                RegimenIva = proveedor.RegimenIva,        // copiado del proveedor
                Observaciones = dto.Observaciones?.Trim()
            };

            // ── Líneas ──
            foreach (var lineaDto in dto.Lineas)
            {
                var codigoProducto = lineaDto.CodigoProducto.Trim().ToUpperInvariant();

                var producto = await _productoRepository.GetProductByCodigoAsync(codigoProducto);
                if (producto == null)
                {
                    throw new ReglaNegocioException($"El producto '{codigoProducto}' no existe.", 400);
                }
                if (!producto.Activo)
                {
                    throw new ReglaNegocioException($"El producto '{codigoProducto}' está dado de baja.", 400);
                }

                var tipoIva = await _tipoIvaRepository.GetTipoIvaByCodigoAsync(producto.CodigoIva);
                if (tipoIva == null)
                {
                    throw new ReglaNegocioException($"El tipo de IVA '{producto.CodigoIva}' del producto '{codigoProducto}' no existe.", 400);
                }

                // Precio: el del DTO o, si no viene, el de COMPRA del producto
                var precioUnitario = lineaDto.PrecioUnitario ?? producto.PrecioCompra;

                var (porcentajeIva, porcentajeRecargo) = CalculadoraImportes.ObtenerPorcentajes(pedido.RegimenIva, tipoIva);

                var (bruto, descuento, baseImponible) = CalculadoraImportes.CalcularLinea(
                    lineaDto.Cantidad, precioUnitario, lineaDto.PorcentajeDescuento);

                pedido.Lineas.Add(new LineaPedidoCompra
                {
                    Id = Guid.NewGuid(),
                    CodigoProducto = producto.CodigoProducto,
                    Cantidad = lineaDto.Cantidad,
                    PrecioUnitario = precioUnitario,
                    PorcentajeDescuento = lineaDto.PorcentajeDescuento,
                    ImporteBruto = bruto,
                    ImporteDescuento = descuento,
                    BaseImponible = baseImponible,
                    CodigoIva = tipoIva.CodigoIva,
                    PorcentajeIva = porcentajeIva,
                    PorcentajeRecargo = porcentajeRecargo
                });
            }   // ← fin del foreach de líneas

            // ── Desglose por tipo de IVA y totales (una vez, con todas las líneas) ──
            var desglose = CalculadoraImportes.CalcularDesglose(
                pedido.Lineas.Select(l => new LineaFiscal(l.CodigoIva, l.BaseImponible, l.PorcentajeIva, l.PorcentajeRecargo)));

            foreach (var d in desglose)
            {
                pedido.Impuestos.Add(new PedidoCompraImpuesto
                {
                    Id = Guid.NewGuid(),
                    CodigoIva = d.CodigoIva,
                    BaseImponible = d.BaseImponible,
                    PorcentajeIva = d.PorcentajeIva,
                    CuotaIva = d.CuotaIva,
                    PorcentajeRecargo = d.PorcentajeRecargo,
                    CuotaRecargo = d.CuotaRecargo
                });
            }

            pedido.ImporteBruto = pedido.Lineas.Sum(l => l.ImporteBruto);
            pedido.ImporteDescuento = pedido.Lineas.Sum(l => l.ImporteDescuento);
            pedido.BaseImponible = pedido.Lineas.Sum(l => l.BaseImponible);
            pedido.CuotaIva = desglose.Sum(d => d.CuotaIva);
            pedido.CuotaRecargo = desglose.Sum(d => d.CuotaRecargo);
            pedido.ImporteLiquido = pedido.BaseImponible + pedido.CuotaIva + pedido.CuotaRecargo;

            // ── Número y guardado (una vez) ──
            await _pedidoCompraRepository.AddPedidoCompraAsync(pedido);

            const int maxIntentos = 3;
            for (var intento = 1; ; intento++)
            {
                pedido.Numero = await _pedidoCompraRepository.GetSiguienteNumeroAsync(fecha.Year);
                try
                {
                    await _pedidoCompraRepository.GuardarCambiosAsync();
                    break;
                }
                catch (DbUpdateException ex) when (EsNumeroDuplicado(ex))
                {
                    if (intento == maxIntentos)
                    {
                        throw new ReglaNegocioException("No se ha podido asignar un número al pedido. Inténtalo de nuevo.", 409);
                    }
                }
            }

            return await GetByNumeroAsync(pedido.Numero);
        }

        // Confirmar: el pedido se ha enviado al proveedor (no mueve stock)
        public async Task<PedidoCompra> ConfirmarAsync(string numero)
        {
            var pedido = await GetByNumeroAsync(numero);

            if (pedido.Estado != EstadoPedido.Borrador)
            {
                throw new ReglaNegocioException(
                    $"Solo se pueden confirmar pedidos en borrador. El pedido '{pedido.Numero}' está {pedido.Estado}.", 409);
            }

            pedido.Estado = EstadoPedido.Confirmado;
            await _pedidoCompraRepository.GuardarCambiosAsync();
            return pedido;
        }

        // Recibir: la mercancía ha llegado → SUMA stock y crea movimientos de entrada
        public async Task<PedidoCompra> RecibirAsync(string numero)
        {
            var pedido = await GetByNumeroAsync(numero);

            if (pedido.Estado != EstadoPedido.Confirmado)
            {
                throw new ReglaNegocioException(
                    $"Solo se pueden recibir pedidos confirmados. El pedido '{pedido.Numero}' está {pedido.Estado}.", 409);
            }

            // Agrupar por producto (por si un producto está en varias líneas)
            var porProducto = pedido.Lineas
                .GroupBy(l => l.CodigoProducto)
                .Select(g => new
                {
                    Producto = g.First().Producto,
                    CantidadTotal = g.Sum(l => l.Cantidad)
                });

            foreach (var p in porProducto)
            {
                p.Producto.StockActual += p.CantidadTotal;

                await _movimientoStockRepository.AddMovimientoAsync(new MovimientoStock
                {
                    Id = Guid.NewGuid(),
                    Fecha = DateTime.Now,
                    Tipo = TipoMovimiento.Entrada,
                    Cantidad = p.CantidadTotal,
                    Concepto = $"Recepción {pedido.Numero}",
                    CodigoProducto = p.Producto.CodigoProducto,
                    PedidoCompraId = pedido.Id
                });
            }

            pedido.Estado = EstadoPedido.Completado;

            // Un solo guardado: stock + movimientos + estado (todo o nada)
            await _pedidoCompraRepository.GuardarCambiosAsync();
            return pedido;
        }

        // Cancelar: solo si aún no se ha recibido (no mueve stock)
        public async Task<PedidoCompra> CancelarAsync(string numero)
        {
            var pedido = await GetByNumeroAsync(numero);

            if (pedido.Estado == EstadoPedido.Completado || pedido.Estado == EstadoPedido.Cancelado)
            {
                throw new ReglaNegocioException(
                    $"No se puede cancelar el pedido '{pedido.Numero}' porque está {pedido.Estado}.", 409);
            }

            pedido.Estado = EstadoPedido.Cancelado;
            await _pedidoCompraRepository.GuardarCambiosAsync();
            return pedido;
        }

        // SQL Server: 2601 y 2627 = clave o índice único duplicado (solo el del Numero)
        private static bool EsNumeroDuplicado(DbUpdateException ex)
        {
            return ex.InnerException is SqlException sqlEx
                && (sqlEx.Number == 2601 || sqlEx.Number == 2627)
                && sqlEx.Message.Contains("Numero");
        }
    }
}