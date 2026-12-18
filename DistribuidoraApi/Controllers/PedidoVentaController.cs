using AutoMapper;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoVentaController : ControllerBase
    {
        private readonly IPedidoVentaService _pedidoVentaService;
        private readonly IMapper _mapper;

        public PedidoVentaController(IPedidoVentaService pedidoVentaService, IMapper mapper)
        {
            _pedidoVentaService = pedidoVentaService;
            _mapper = mapper;
        }

        // GET: api/pedidoventa
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pedidos = await _pedidoVentaService.GetAllAsync();
            return Ok(_mapper.Map<List<PedidoVentaResponseDTO>>(pedidos));
        }

        // GET: api/pedidoventa/{numero}
        [HttpGet("{numero}")]
        public async Task<IActionResult> GetByNumero(string numero)
        {
            try
            {
                var pedido = await _pedidoVentaService.GetByNumeroAsync(numero);
                return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidoventa
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] AddPedidoVentaRequestDTO crearPedidoVentaRequestDTO)
        {
            try
            {
                var pedido = await _pedidoVentaService.CrearAsync(crearPedidoVentaRequestDTO);
                var pedidoDTO = _mapper.Map<PedidoVentaResponseDTO>(pedido);
                return CreatedAtAction(nameof(GetByNumero), new { numero = pedido.Numero }, pedidoDTO);
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidoventa/{numero}/confirmar
        [HttpPost("{numero}/confirmar")]
        public async Task<IActionResult> Confirmar(string numero)
        {
            try
            {
                var pedido = await _pedidoVentaService.ConfirmarAsync(numero);
                return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidoventa/{numero}/servir
        [HttpPost("{numero}/servir")]
        public async Task<IActionResult> Servir(string numero)
        {
            try
            {
                var pedido = await _pedidoVentaService.ServirAsync(numero);
                return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }

        // POST: api/pedidoventa/{numero}/cancelar
        [HttpPost("{numero}/cancelar")]
        public async Task<IActionResult> Cancelar(string numero)
        {
            try
            {
                var pedido = await _pedidoVentaService.CancelarAsync(numero);
                return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
            }
            catch (ReglaNegocioException ex)
            {
                return StatusCode(ex.CodigoEstado, ex.Message);
            }
        }
    }
}