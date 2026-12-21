using AutoMapper;
using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        // Inyección de dependencias del contexto de base de datos DistribuidoraDbContext

        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IUnidadMedidaRepository _unidadMedidaRepository;
        private readonly IMapper _mapper;
        private readonly IMovimientoStockRepository _movimientoStockRepository; 

        // Constructor del controlador que recibe el contexto de base de datos como parámetro
        //implementar el automapper para mapear entre el DTO y la entidad
        public ProductoController(IProductoRepository productoRepository, ICategoriaRepository categoriaRepository, IUnidadMedidaRepository unidadMedidaRepository, IMapper mapper, IMovimientoStockRepository movimientoStockRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
            _unidadMedidaRepository = unidadMedidaRepository;
            _mapper = mapper;
            _movimientoStockRepository = movimientoStockRepository;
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

        [HttpGet("codigo/{codigoProducto}")]
        public async Task<IActionResult> GetProductByCode(string codigoProducto)
        {
            // Validación del parámetro de entrada
            if (string.IsNullOrWhiteSpace(codigoProducto))
            {
                return BadRequest("El código del producto no puede estar vacío.");
            }

            // Normaliza el código igual que al guardarlo
            var codigo = codigoProducto.Trim().ToUpperInvariant();

            // Busca el producto en la base de datos por su código
            var producto = await _productoRepository.GetProductByCodigoAsync(codigo);

            // Si no se encuentra el producto, devuelve un 404 Not Found
            if (producto == null)
            {
                return NotFound($"No existe ningún producto con el código '{codigo}'.");
            }

            // Mapear el producto a un DTO de salida para no exponer la entidad directamente
            var productoDTO = _mapper.Map<ProductoResponseDTO>(producto);
            return Ok(productoDTO);
        }

        // POST: api/producto
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddProductoRequestDTO addProductoRequestDTO)
        {
            // Normalizar códigos y aplicar valores por defecto
            var codigo = addProductoRequestDTO.CodigoProducto.Trim().ToUpperInvariant();

            var codigoCategoria = string.IsNullOrWhiteSpace(addProductoRequestDTO.CodigoCategoria)
                ? "GEN"
                : addProductoRequestDTO.CodigoCategoria.Trim().ToUpperInvariant();

            var codigoMedida = string.IsNullOrWhiteSpace(addProductoRequestDTO.CodigoMedida)
                ? "UD"
                : addProductoRequestDTO.CodigoMedida.Trim().ToUpperInvariant();

            // Reglas de negocio
            if (await _productoRepository.GetProductByCodigoAsync(codigo) != null)
                return Conflict($"Ya existe un producto con el código '{codigo}'.");

            if (await _categoriaRepository.GetCategoriaByCodigoAsync(codigoCategoria) == null)
                return BadRequest($"La categoría '{codigoCategoria}' no existe.");

            if (await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigoMedida) == null)
                return BadRequest($"La unidad de medida '{codigoMedida}' no existe.");

            // DTO de entrada → entidad (AutoMapper) + valores normalizados
            var productoDomainModel = _mapper.Map<Producto>(addProductoRequestDTO);
            productoDomainModel.Id = Guid.NewGuid();
            productoDomainModel.CodigoProducto = codigo;
            productoDomainModel.Nombre = addProductoRequestDTO.Nombre.Trim();
            productoDomainModel.CodigoCategoria = codigoCategoria;
            productoDomainModel.CodigoMedida = codigoMedida;

            await _productoRepository.AddProductAsync(productoDomainModel);

            // Entidad → DTO de salida
            var productoDTO = _mapper.Map<ProductoResponseDTO>(productoDomainModel);
            return CreatedAtAction(nameof(GetProductByCode), new { codigoProducto = productoDomainModel.CodigoProducto }, productoDTO);
        }

        [HttpPut("{codigoProducto}")]
        public async Task<IActionResult> Update([Required] string codigoProducto, UpdateProductoRequest updateProductoRequest) 
        {
            //obtener el producto de la base de datos
            var productDomainModel = await _productoRepository.GetProductByCodigoAsync(codigoProducto);
            //comprobar si existe, si no existe devolver un 404
            if(productDomainModel == null)
            {
                return NotFound();
            }
            //comprobar si la categoria existe, si no existe devolver un 400
            if(updateProductoRequest.CodigoCategoria != null)
            {
                var categoria = await _categoriaRepository.GetCategoriaByCodigoAsync(updateProductoRequest.CodigoCategoria);
                if (categoria == null)
                {
                    return BadRequest($"La categoría '{updateProductoRequest.CodigoCategoria}' no existe.");
                }
            }
            //comprobar si la unidad de medida existe, si no existe devolver un 400
            if (updateProductoRequest.CodigoMedida != null)
            { 
                var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(updateProductoRequest.CodigoMedida);
                if (unidadMedida == null)
                {
                    return BadRequest($"La unidad de medida '{updateProductoRequest.CodigoMedida}' no existe.");
                }
            }

            //mapear dto a domain model
            productDomainModel = _mapper.Map(updateProductoRequest, productDomainModel);


            //mapear domain model a dto de salida
            var productoDTO = _mapper.Map<ProductoResponseDTO>(productDomainModel);

            //devolver un 200 OK con el producto actualizado
            return Ok(productoDTO);
        }

        //No se borran los productos, se dan de baja
        [HttpDelete("{codigoProducto}")]
        public async Task<IActionResult> Delete(string codigoProducto)
        {
            var codigo = codigoProducto.Trim().ToUpperInvariant();
            ////obtener el producto de la base de datos
            var desactivado = await _productoRepository.DeleteProductAsync(codigo);
            if (!desactivado)
            {
                return NotFound($"No existe ningún producto con el código '{codigo}'.");
            }

            return Ok($"Se ha dado de baja el producto {codigo} correctamente.");
        }

        // GET: api/producto/codigo/{codigoProducto}/movimientos
        [HttpGet("codigo/{codigoProducto}/movimientos")]
        public async Task<IActionResult> GetMovimientos(string codigoProducto)
        {
            var codigo = codigoProducto.Trim().ToUpperInvariant();

            // Comprobar que el producto existe
            var producto = await _productoRepository.GetProductByCodigoAsync(codigo);
            if (producto == null)
            {
                return NotFound($"No existe ningún producto con el código '{codigo}'.");
            }

            var movimientos = await _movimientoStockRepository.GetMovimientosByProductoAsync(codigo);
            return Ok(_mapper.Map<List<MovimientoStockResponseDTO>>(movimientos));
        }
    }
}
