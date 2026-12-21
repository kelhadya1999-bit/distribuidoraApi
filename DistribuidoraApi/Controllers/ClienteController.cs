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
    public class ClienteController : ControllerBase
    {
        // Inyectar dependencias
        private readonly IClienteRepository _clienteRepository;
        private readonly IMapper _mapper;

        public ClienteController(IClienteRepository clienteRepository, IMapper mapper)
        {
            _clienteRepository = clienteRepository;
            _mapper = mapper;
        }

        // GET: api/cliente
        [HttpGet]
        public async Task<IActionResult> GetAllClientes()
        {
            var clientes = await _clienteRepository.GetAllClientesAsync();

            // Entidades → DTOs de salida
            var clientesDTO = _mapper.Map<List<ClienteResponseDTO>>(clientes);
            return Ok(clientesDTO);
        }

        // GET: api/cliente/{codigoCliente}
        [HttpGet("{codigoCliente}")]
        public async Task<IActionResult> GetClienteByCodigo(string codigoCliente)
        {
            var codigo = codigoCliente.Trim().ToUpperInvariant();

            var cliente = await _clienteRepository.GetClienteByCodigoAsync(codigo);
            if (cliente == null)
            {
                return Problem(detail: $"No existe ningún cliente con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            var clienteDTO = _mapper.Map<ClienteResponseDTO>(cliente);
            return Ok(clienteDTO);
        }

        // POST: api/cliente
        [HttpPost]
        [Authorize(Roles = Roles.AdminComercial)]
        public async Task<IActionResult> AddCliente([FromBody] AddClienteRequestDTO addClienteRequestDTO)
        {
            // Normalizar código y NIF/CIF (mayúsculas, sin espacios ni guiones)
            var codigo = addClienteRequestDTO.CodigoCliente.Trim().ToUpperInvariant();
            var nifCif = addClienteRequestDTO.NifCif.Replace(" ", "").Replace("-", "").ToUpperInvariant();

            // El código no puede estar repetido
            if (await _clienteRepository.GetClienteByCodigoAsync(codigo) != null)
            {
                return Problem(detail: $"Ya existe un cliente con el código '{codigo}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // El NIF/CIF no puede estar repetido
            if (await _clienteRepository.GetClienteByNifCifAsync(nifCif) != null)
            {
                return Problem(detail: $"Ya existe un cliente con el NIF/CIF '{nifCif}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // DTO de entrada → entidad + valores normalizados
            var cliente = _mapper.Map<Cliente>(addClienteRequestDTO);
            cliente.Id = Guid.NewGuid();
            cliente.CodigoCliente = codigo;
            cliente.NifCif = nifCif;
            cliente.RazonSocial = addClienteRequestDTO.RazonSocial.Trim();
            cliente.Activo = true;

            await _clienteRepository.AddClienteAsync(cliente);

            // Entidad → DTO de salida y 201 Created
            var clienteDTO = _mapper.Map<ClienteResponseDTO>(cliente);
            return CreatedAtAction(nameof(GetClienteByCodigo), new { codigoCliente = cliente.CodigoCliente }, clienteDTO);
        }

        // PUT: api/cliente/{codigoCliente}
        [HttpPut("{codigoCliente}")]
        [Authorize(Roles = Roles.AdminComercial)]
        public async Task<IActionResult> UpdateCliente(string codigoCliente, [FromBody] UpdateClienteRequestDTO updateClienteRequestDTO)
        {
            // Normalizar el código de la URL
            var codigo = codigoCliente.Trim().ToUpperInvariant();

            // Comprobar que existe
            var cliente = await _clienteRepository.GetClienteByCodigoAsync(codigo);
            if (cliente == null)
            {
                return Problem(detail: $"No existe ningún cliente con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            // Normalizar el NIF/CIF igual que en el POST
            var nifCif = updateClienteRequestDTO.NifCif.Replace(" ", "").Replace("-", "").ToUpperInvariant();

            // El NIF/CIF no puede tenerlo OTRO cliente
            var clienteConEseNif = await _clienteRepository.GetClienteByNifCifAsync(nifCif);
            if (clienteConEseNif != null && clienteConEseNif.Id != cliente.Id)
            {
                return Problem(detail: $"Ya existe otro cliente con el NIF/CIF '{nifCif}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // DTO → entidad existente (el código no se cambia; el NIF y el estado sí)
            _mapper.Map(updateClienteRequestDTO, cliente);
            cliente.NifCif = nifCif;
            cliente.RazonSocial = updateClienteRequestDTO.RazonSocial.Trim();

            await _clienteRepository.UpdateClienteAsync(cliente);

            // Devolver el cliente actualizado
            var clienteDTO = _mapper.Map<ClienteResponseDTO>(cliente);
            return Ok(clienteDTO);
        }

        // DELETE: api/cliente/{codigoCliente}
        [HttpDelete("{codigoCliente}")]
        [Authorize(Roles = Roles.AdminComercial)]
        public async Task<IActionResult> DeleteCliente(string codigoCliente)
        {
            // Normalizar el código de la URL
            var codigo = codigoCliente.Trim().ToUpperInvariant();

            // Baja lógica: el repositorio pone Activo = false
            var desactivado = await _clienteRepository.DesactivarClienteAsync(codigo);
            if (!desactivado)
            {
                return Problem(detail: $"No existe ningún cliente con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            return NoContent();   // 204: dado de baja correctamente
        }
    }
}