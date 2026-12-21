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
            var pedido = await _pedidoVentaService.GetByNumeroAsync(numero);
            return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
        }

        // POST: api/pedidoventa
        [HttpPost]
        [Authorize(Roles = Roles.AdminComercial)]
        public async Task<IActionResult> Crear([FromBody] AddPedidoVentaRequestDTO addPedidoVentaRequestDTO)
        {
            var pedido = await _pedidoVentaService.CrearAsync(addPedidoVentaRequestDTO);
            var pedidoDTO = _mapper.Map<PedidoVentaResponseDTO>(pedido);
            return CreatedAtAction(nameof(GetByNumero), new { numero = pedido.Numero }, pedidoDTO);
        }

        // POST: api/pedidoventa/{numero}/confirmar
        [HttpPost("{numero}/confirmar")]
        [Authorize(Roles = Roles.AdminComercial)]
        public async Task<IActionResult> Confirmar(string numero)
        {
            var pedido = await _pedidoVentaService.ConfirmarAsync(numero);
            return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
        }

        // POST: api/pedidoventa/{numero}/servir
        [HttpPost("{numero}/servir")]
        [Authorize(Roles = Roles.AdminComercialAlmacen)]
        public async Task<IActionResult> Servir(string numero)
        {
            var pedido = await _pedidoVentaService.ServirAsync(numero);
            return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
        }

        // POST: api/pedidoventa/{numero}/cancelar
        [HttpPost("{numero}/cancelar")]
        [Authorize(Roles = Roles.AdminComercial)]
        public async Task<IActionResult> Cancelar(string numero)
        {
            var pedido = await _pedidoVentaService.CancelarAsync(numero);
            return Ok(_mapper.Map<PedidoVentaResponseDTO>(pedido));
        }
    }
}