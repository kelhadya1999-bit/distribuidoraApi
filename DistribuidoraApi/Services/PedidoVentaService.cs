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

            public PedidoVentaService(
                IPedidoVentaRepository pedidoVentaRepository,
                IClienteRepository clienteRepository,
                IProductoRepository productoRepository,
                ITipoIvaRepository tipoIvaRepository)
            {
                _pedidoVentaRepository = pedidoVentaRepository;
                _clienteRepository = clienteRepository;
                _productoRepository = productoRepository;
                _tipoIvaRepository = tipoIvaRepository;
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
        
            // SQL Server: 2601 y 2627 son los errores de clave o índice único duplicado
            private static bool EsNumeroDuplicado(DbUpdateException ex)
            {
                return ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601 || sqlEx.Number == 2627);
            }
        }
    }
