using AutoMapper;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoCompraController : ControllerBase
    {
        private readonly IPedidoCompraService _pedidoCompraService;
        private readonly IMapper _mapper;

        public PedidoCompraController(IPedidoCompraService pedidoCompraService, IMapper mapper)
        {
            _pedidoCompraService = pedidoCompraService;
            _mapper = mapper;
        }

        // GET: api/pedidocompra
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pedidos = await _pedidoCompraService.GetAllAsync();
            return Ok(_mapper.Map<List<PedidoCompraResponseDTO>>(pedidos));
        }

        // GET: api/pedidocompra/{numero}
        [HttpGet("{numero}")]
        public async Task<IActionResult> GetByNumero(string numero)
        {
            try
            {
                var pedido = await _pedidoCompraService.GetByNumeroAsync(numero);
                return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidocompra
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] AddPedidoCompraRequestDTO addPedidoCompraRequestDTO)
        {
            try
            {
                var pedido = await _pedidoCompraService.CrearAsync(addPedidoCompraRequestDTO);
                var pedidoDTO = _mapper.Map<PedidoCompraResponseDTO>(pedido);
                return CreatedAtAction(nameof(GetByNumero), new { numero = pedido.Numero }, pedidoDTO);
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidocompra/{numero}/confirmar
        [HttpPost("{numero}/confirmar")]
        public async Task<IActionResult> Confirmar(string numero)
        {
            try
            {
                var pedido = await _pedidoCompraService.ConfirmarAsync(numero);
                return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidocompra/{numero}/recibir
        [HttpPost("{numero}/recibir")]
        public async Task<IActionResult> Recibir(string numero)
        {
            try
            {
                var pedido = await _pedidoCompraService.RecibirAsync(numero);
                return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidocompra/{numero}/cancelar
        [HttpPost("{numero}/cancelar")]
        public async Task<IActionResult> Cancelar(string numero)
        {
            try
            {
                var pedido = await _pedidoCompraService.CancelarAsync(numero);
                return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }
    }
}