using AutoMapper;
using DistribuidoraApi.Authorization;
using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductoController : ControllerBase
    {
        // Inyección de dependencias: repositorios y AutoMapper
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IUnidadMedidaRepository _unidadMedidaRepository;
        private readonly ITipoIvaRepository _tipoIvaRepository;
        private readonly IMovimientoStockRepository _movimientoStockRepository;
        private readonly IMapper _mapper;

        // Valores por defecto cuando no se indican
        private const string CategoriaPorDefecto = "GEN";
        private const string MedidaPorDefecto = "UD";
        private const string IvaPorDefecto = "G";

        public ProductoController(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository,
            IUnidadMedidaRepository unidadMedidaRepository,
            ITipoIvaRepository tipoIvaRepository,
            IMovimientoStockRepository movimientoStockRepository,
            IMapper mapper)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
            _unidadMedidaRepository = unidadMedidaRepository;
            _tipoIvaRepository = tipoIvaRepository;
            _movimientoStockRepository = movimientoStockRepository;
            _mapper = mapper;
        }

        // GET: api/producto?buscar=...&codigoCategoria=...&bajoMinimos=...&ordenarPor=...&pagina=...
        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] ProductoQueryParameters parametros)
        {
            var (productos, totalRegistros) = await _productoRepository.GetProductosAsync(parametros);

            var resultado = new PagedResultDTO<ProductoResponseDTO>
            {
                Items = _mapper.Map<List<ProductoResponseDTO>>(productos),
                Pagina = parametros.Pagina,
                TamanoPagina = parametros.TamanoPagina,
                TotalRegistros = totalRegistros
            };

            return Ok(resultado);
        }

        // GET: api/producto/codigo/{codigoProducto}
        [HttpGet("codigo/{codigoProducto}")]
        public async Task<IActionResult> GetProductByCode(string codigoProducto)
        {
            var codigo = codigoProducto.Trim().ToUpperInvariant();

            var producto = await _productoRepository.GetProductByCodigoAsync(codigo);
            if (producto == null)
            {
                return Problem(detail: $"No existe ningún producto con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            return Ok(_mapper.Map<ProductoResponseDTO>(producto));
        }

        // POST: api/producto
        [HttpPost]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Create([FromBody] AddProductoRequestDTO addProductoRequestDTO)
        {
            // Normalizar códigos y aplicar valores por defecto
            var codigo = addProductoRequestDTO.CodigoProducto.Trim().ToUpperInvariant();
            var codigoCategoria = NormalizarODefecto(addProductoRequestDTO.CodigoCategoria, CategoriaPorDefecto);
            var codigoMedida = NormalizarODefecto(addProductoRequestDTO.CodigoMedida, MedidaPorDefecto);
            var codigoIva = NormalizarODefecto(addProductoRequestDTO.CodigoIva, IvaPorDefecto);

            // El código no puede estar repetido
            if (await _productoRepository.GetProductByCodigoAsync(codigo) != null)
            {
                return Problem(detail: $"Ya existe un producto con el código '{codigo}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // Categoría, unidad e IVA deben existir
            var errorReferencias = await ValidarReferenciasAsync(codigoCategoria, codigoMedida, codigoIva);
            if (errorReferencias != null)
            {
                return errorReferencias;
            }

            // DTO de entrada → entidad + valores normalizados
            var producto = _mapper.Map<Producto>(addProductoRequestDTO);
            producto.Id = Guid.NewGuid();
            producto.CodigoProducto = codigo;
            producto.Nombre = addProductoRequestDTO.Nombre.Trim();
            producto.CodigoCategoria = codigoCategoria;
            producto.CodigoMedida = codigoMedida;
            producto.CodigoIva = codigoIva;
            producto.StockActual = 0;
            producto.Activo = true;

            await _productoRepository.AddProductAsync(producto);

            var productoDTO = _mapper.Map<ProductoResponseDTO>(producto);
            return CreatedAtAction(nameof(GetProductByCode), new { codigoProducto = producto.CodigoProducto }, productoDTO);
        }

        // PUT: api/producto/{codigoProducto}
        [HttpPut("{codigoProducto}")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Update(string codigoProducto, [FromBody] UpdateProductoRequest updateProductoRequest)
        {
            // Normalizar códigos y aplicar valores por defecto
            var codigo = codigoProducto.Trim().ToUpperInvariant();
            var codigoCategoria = NormalizarODefecto(updateProductoRequest.CodigoCategoria, CategoriaPorDefecto);
            var codigoMedida = NormalizarODefecto(updateProductoRequest.CodigoMedida, MedidaPorDefecto);
            var codigoIva = NormalizarODefecto(updateProductoRequest.CodigoIva, IvaPorDefecto);

            // El producto debe existir
            var producto = await _productoRepository.GetProductByCodigoAsync(codigo);
            if (producto == null)
            {
                return Problem(detail: $"No existe ningún producto con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            // Categoría, unidad e IVA deben existir
            var errorReferencias = await ValidarReferenciasAsync(codigoCategoria, codigoMedida, codigoIva);
            if (errorReferencias != null)
            {
                return errorReferencias;
            }

            // DTO → entidad existente + valores normalizados (al final, para que no se sobrescriban)
            _mapper.Map(updateProductoRequest, producto);
            producto.Nombre = updateProductoRequest.Nombre.Trim();
            producto.CodigoCategoria = codigoCategoria;
            producto.CodigoMedida = codigoMedida;
            producto.CodigoIva = codigoIva;
            // StockActual no se toca: solo cambia con movimientos de stock

            await _productoRepository.UpdateProductAsync(producto);   // ← guarda los cambios

            return Ok(_mapper.Map<ProductoResponseDTO>(producto));
        }

        // DELETE: api/producto/{codigoProducto}  (baja lógica: Activo = false)
        [HttpDelete("{codigoProducto}")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Delete(string codigoProducto)
        {
            var codigo = codigoProducto.Trim().ToUpperInvariant();

            var desactivado = await _productoRepository.DeleteProductAsync(codigo);
            if (!desactivado)
            {
                return Problem(detail: $"No existe ningún producto con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            return NoContent();   // 204: dado de baja correctamente
        }

        // GET: api/producto/codigo/{codigoProducto}/movimientos
        [HttpGet("codigo/{codigoProducto}/movimientos")]
        public async Task<IActionResult> GetMovimientos(string codigoProducto)
        {
            var codigo = codigoProducto.Trim().ToUpperInvariant();

            var producto = await _productoRepository.GetProductByCodigoAsync(codigo);
            if (producto == null)
            {
                return Problem(detail: $"No existe ningún producto con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            var movimientos = await _movimientoStockRepository.GetMovimientosByProductoAsync(codigo);
            return Ok(_mapper.Map<List<MovimientoStockResponseDTO>>(movimientos));
        }

        // ── Métodos auxiliares (privados: no son endpoints) ──

        // Si el código viene vacío, devuelve el valor por defecto; si no, lo normaliza
        private static string NormalizarODefecto(string? codigo, string porDefecto)
        {
            return string.IsNullOrWhiteSpace(codigo) ? porDefecto : codigo.Trim().ToUpperInvariant();
        }

        // Comprueba que categoría, unidad de medida y tipo de IVA existen.
        // Devuelve null si todo es correcto, o la respuesta de error si algo falla.
        private async Task<IActionResult?> ValidarReferenciasAsync(string codigoCategoria, string codigoMedida, string codigoIva)
        {
            if (await _categoriaRepository.GetCategoriaByCodigoAsync(codigoCategoria) == null)
            {
                return Problem(detail: $"La categoría '{codigoCategoria}' no existe.",
                    statusCode: StatusCodes.Status400BadRequest, title: "Solicitud no válida");
            }

            if (await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigoMedida) == null)
            {
                return Problem(detail: $"La unidad de medida '{codigoMedida}' no existe.",
                    statusCode: StatusCodes.Status400BadRequest, title: "Solicitud no válida");
            }

            if (await _tipoIvaRepository.GetTipoIvaByCodigoAsync(codigoIva) == null)
            {
                return Problem(detail: $"El tipo de IVA '{codigoIva}' no existe.",
                    statusCode: StatusCodes.Status400BadRequest, title: "Solicitud no válida");
            }

            return null;
        }
    }
}