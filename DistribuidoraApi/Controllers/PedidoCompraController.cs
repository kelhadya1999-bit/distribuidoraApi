using AutoMapper;
using DistribuidoraApi.Authorization;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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
            var pedido = await _pedidoCompraService.GetByNumeroAsync(numero);
            return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
        }

        // POST: api/pedidocompra
        [HttpPost]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Crear([FromBody] AddPedidoCompraRequestDTO addPedidoCompraRequestDTO)
        {
            var pedido = await _pedidoCompraService.CrearAsync(addPedidoCompraRequestDTO);
            var pedidoDTO = _mapper.Map<PedidoCompraResponseDTO>(pedido);
            return CreatedAtAction(nameof(GetByNumero), new { numero = pedido.Numero }, pedidoDTO);
        }

        // POST: api/pedidocompra/{numero}/confirmar
        [HttpPost("{numero}/confirmar")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Confirmar(string numero)
        {
            var pedido = await _pedidoCompraService.ConfirmarAsync(numero);
            return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
        }

        // POST: api/pedidocompra/{numero}/recibir
        [HttpPost("{numero}/recibir")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Recibir(string numero)
        {
            var pedido = await _pedidoCompraService.RecibirAsync(numero);
            return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
        }

        // POST: api/pedidocompra/{numero}/cancelar
        [HttpPost("{numero}/cancelar")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> Cancelar(string numero)
        {
            var pedido = await _pedidoCompraService.CancelarAsync(numero);
            return Ok(_mapper.Map<PedidoCompraResponseDTO>(pedido));
        }
    }
}