    using DistribuidoraApi.Models.Domain;
    using DistribuidoraApi.Models.DTO;
    using DistribuidoraApi.Repositories;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;

    namespace DistribuidoraApi.Services
    {
        public class PedidoVentaService : IPedidoVentaService
        {
            private readonly IPedidoVentaRepository _pedidoVentaRepository;
            private readonly IClienteRepository _clienteRepository;
            private readonly IProductoRepository _productoRepository;
            private readonly ITipoIvaRepository _tipoIvaRepository;

        private readonly IMovimientoStockRepository _movimientoStockRepository;
            public PedidoVentaService(
                IPedidoVentaRepository pedidoVentaRepository,
                IClienteRepository clienteRepository,
                IProductoRepository productoRepository,
                ITipoIvaRepository tipoIvaRepository,
                IMovimientoStockRepository movimientoStockRepository)
            {
                _pedidoVentaRepository = pedidoVentaRepository;
                _clienteRepository = clienteRepository;
                _productoRepository = productoRepository;
                _tipoIvaRepository = tipoIvaRepository;
                _movimientoStockRepository = movimientoStockRepository;
            }

            //obtener topds los pedidos de venta
            public async Task<List<PedidoVenta>> GetAllAsync()
            {
                return await _pedidoVentaRepository.GetAllPedidosVentaAsync();
            }

            //obtener el pedido de venta por numero
            public async Task<PedidoVenta> GetByNumeroAsync(string numero)
            {
               var numeroPedido = numero.Trim().ToUpperInvariant();
                var pedido = await _pedidoVentaRepository.GetPedidoVentaByNumeroAsync(numeroPedido);
                if (pedido == null)
                {
                    throw new ReglaNegocioException($"Pedido de venta con número '{numero}' no encontrado.",404);
                }
                return pedido;
            }
        //crear un nuevo pedido de venta
        public async Task<PedidoVenta> CrearAsync(AddPedidoVentaRequestDTO dto)
        {
            // validar que el cliente exista y esté activo
            var codigoCliente = dto.CodigoCliente.Trim().ToUpperInvariant();
            var cliente = await _clienteRepository.GetClienteByCodigoAsync(codigoCliente);
            if (cliente == null)
            {
                throw new ReglaNegocioException($"Cliente con código '{codigoCliente}' no encontrado.", 404);
            }
            if (!cliente.Activo)
            {
                throw new ReglaNegocioException($"Cliente con código '{codigoCliente}' no está activo.", 400);
            }

            // cabecera del pedido
            var fecha = dto.Fecha ?? DateTime.Today;
            var pedido = new PedidoVenta
            {
                Id = Guid.NewGuid(),
                Fecha = fecha,
                Estado = EstadoPedido.Borrador,
                CodigoCliente = cliente.CodigoCliente,
                RegimenIva = cliente.RegimenIva,           // copiado del cliente
                Observaciones = dto.Observaciones?.Trim()
            };

            // líneas del pedido
            foreach (var lineaDto in dto.Lineas)
            {
                //validar que el producto exista y esté activo
                var codigoProducto = lineaDto.CodigoProducto.Trim().ToUpperInvariant();
                var producto = await _productoRepository.GetProductByCodigoAsync(codigoProducto);
                if (producto == null)
                {
                    throw new ReglaNegocioException($"Producto con código '{codigoProducto}' no encontrado.", 404);
                }
                if (!producto.Activo)
                {
                    throw new ReglaNegocioException($"Producto con código '{codigoProducto}' no está activo.", 400);
                }
                //validar que el tipo de IVA del producto exista
                var tipoIva = await _tipoIvaRepository.GetTipoIvaByCodigoAsync(producto.CodigoIva);
                if (tipoIva == null)
                {
                    throw new ReglaNegocioException($"Tipo de IVA con código '{producto.CodigoIva}' del producto '{codigoProducto}' no encontrado.", 404);
                }
                //precio: si el precioUnitario no se pasa, se toma del producto
                var precioUnitario = lineaDto.PrecioUnitario ?? producto.PrecioVenta;

                // porcentaje iva y retecón según el régimen del cliente
                var (porcentajeIva, porcentajeRecargo) = CalculadoraImportes.ObtenerPorcentajes(cliente.RegimenIva, tipoIva);

                //importe de la línea
                var (bruto, descuento, baseImponible) = CalculadoraImportes.CalcularLinea(
                    lineaDto.Cantidad, precioUnitario, lineaDto.PorcentajeDescuento);

                pedido.Lineas.Add(new LineaPedidoVenta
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
            }
            // ── Desglose por tipo de IVA y totales (UNA vez, con todas las líneas) ──
            var desglose = CalculadoraImportes.CalcularDesglose(
                pedido.Lineas.Select(l => new LineaFiscal(l.CodigoIva, l.BaseImponible, l.PorcentajeIva, l.PorcentajeRecargo)));

            foreach (var d in desglose)
            {
                pedido.Impuestos.Add(new PedidoVentaImpuesto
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

            // ── Número y guardado (UNA vez) ──
            await _pedidoVentaRepository.AddPedidoVentaAsync(pedido);

            const int maxIntentos = 3;
            for (var intento = 1; ; intento++)
            {
                pedido.Numero = await _pedidoVentaRepository.GetSiguienteNumeroAsync(fecha.Year);
                try
                {
                    await _pedidoVentaRepository.GuardarCambiosAsync();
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

            // Devolver el pedido completo
            return await GetByNumeroAsync(pedido.Numero);
        }
        // ── Confirmar: comprueba stock, lo resta y crea movimientos de salida ──
        public async Task<PedidoVenta> ConfirmarAsync(string numero)
        {
            var pedido = await GetByNumeroAsync(numero);

            if (pedido.Estado != EstadoPedido.Borrador)
            {
                throw new ReglaNegocioException(
                    $"Solo se pueden confirmar pedidos en borrador. El pedido '{pedido.Numero}' está {pedido.Estado}.", 409);
            }

            // Agrupar por producto: si un producto está en varias líneas, se suman sus cantidades
            var porProducto = pedido.Lineas
                .GroupBy(l => l.CodigoProducto)
                .Select(g => new
                {
                    Producto = g.First().Producto,        // cargado con Include en el repositorio
                    CantidadTotal = g.Sum(l => l.Cantidad)
                })
                .ToList();

            // Comprobar el stock de TODOS los productos antes de tocar nada
            var sinStock = porProducto
                .Where(p => p.Producto.StockActual < p.CantidadTotal)
                .Select(p => $"{p.Producto.CodigoProducto} (disponible {p.Producto.StockActual}, pedido {p.CantidadTotal})")
                .ToList();

            if (sinStock.Any())
            {
                throw new ReglaNegocioException($"Stock insuficiente: {string.Join("; ", sinStock)}.", 409);
            }

            // Restar el stock y registrar un movimiento de salida por producto
            foreach (var p in porProducto)
            {
                p.Producto.StockActual -= p.CantidadTotal;

                await _movimientoStockRepository.AddMovimientoAsync(new MovimientoStock
                {
                    Id = Guid.NewGuid(),
                    Fecha = DateTime.Now,
                    Tipo = TipoMovimiento.Salida,
                    Cantidad = p.CantidadTotal,
                    Concepto = $"Confirmación {pedido.Numero}",
                    CodigoProducto = p.Producto.CodigoProducto,
                    PedidoVentaId = pedido.Id
                });
            }

            pedido.Estado = EstadoPedido.Confirmado;

            // Un solo guardado: stock + movimientos + estado (todo o nada)
            await _pedidoVentaRepository.GuardarCambiosAsync();
            return pedido;
        }

        // ── Servir: de Confirmado a Completado (el stock ya se restó al confirmar) ──
        public async Task<PedidoVenta> ServirAsync(string numero)
        {
            var pedido = await GetByNumeroAsync(numero);

            if (pedido.Estado != EstadoPedido.Confirmado)
            {
                throw new ReglaNegocioException(
                    $"Solo se pueden servir pedidos confirmados. El pedido '{pedido.Numero}' está {pedido.Estado}.", 409);
            }

            pedido.Estado = EstadoPedido.Completado;
            await _pedidoVentaRepository.GuardarCambiosAsync();
            return pedido;
        }

        // ── Cancelar: si estaba confirmado, devuelve el stock con movimientos de entrada ──
        public async Task<PedidoVenta> CancelarAsync(string numero)
        {
            var pedido = await GetByNumeroAsync(numero);

            if (pedido.Estado == EstadoPedido.Completado || pedido.Estado == EstadoPedido.Cancelado)
            {
                throw new ReglaNegocioException(
                    $"No se puede cancelar el pedido '{pedido.Numero}' porque está {pedido.Estado}.", 409);
            }

            if (pedido.Estado == EstadoPedido.Confirmado)
            {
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
                        Concepto = $"Cancelación {pedido.Numero}",
                        CodigoProducto = p.Producto.CodigoProducto,
                        PedidoVentaId = pedido.Id
                    });
                }
            }

            pedido.Estado = EstadoPedido.Cancelado;
            await _pedidoVentaRepository.GuardarCambiosAsync();
            return pedido;
        }

        // SQL Server: 2601 y 2627 son los errores de clave o índice único duplicado
        private static bool EsNumeroDuplicado(DbUpdateException ex)
            {
                return ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601 || sqlEx.Number == 2627);
            }
        }
    }
