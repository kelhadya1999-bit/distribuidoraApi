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
    public class UnidadMedidaController : ControllerBase
    {
        private readonly IUnidadMedidaRepository _unidadMedidaRepository;
        private readonly IMapper _mapper;

        // Unidad de medida por defecto de los productos: no se puede borrar
        private const string UnidadPorDefecto = "UD";

        public UnidadMedidaController(IUnidadMedidaRepository unidadMedidaRepository, IMapper mapper)
        {
            _unidadMedidaRepository = unidadMedidaRepository;
            _mapper = mapper;
        }

        // GET: api/unidadmedida
        [HttpGet]
        public async Task<IActionResult> GetUnidadMedidas()
        {
            var unidadesMedida = await _unidadMedidaRepository.GetAllUnidadesMedidaAsync();
            return Ok(_mapper.Map<List<UnidadMedidaResponseDTO>>(unidadesMedida));
        }

        // GET: api/unidadmedida/{codigoMedida}
        [HttpGet("{codigoMedida}")]
        public async Task<IActionResult> GetUnidadMedida(string codigoMedida)
        {
            var codigo = codigoMedida.Trim().ToUpperInvariant();

            var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo);
            if (unidadMedida == null)
            {
                return Problem(detail: $"No existe ninguna unidad de medida con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            return Ok(_mapper.Map<UnidadMedidaResponseDTO>(unidadMedida));
        }

        // POST: api/unidadmedida
        [HttpPost]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> AddUnidadMedida([FromBody] AddUnidadMedidaRequestDTO addUnidadMedidaRequestDTO)
        {
            // Normalizar el código (mayúsculas, sin espacios)
            var codigo = addUnidadMedidaRequestDTO.CodigoMedida.Trim().ToUpperInvariant();

            // El código no puede estar repetido
            if (await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo) != null)
            {
                return Problem(detail: $"Ya existe una unidad de medida con el código '{codigo}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // DTO de entrada → entidad + valores normalizados
            var unidadMedida = _mapper.Map<UnidadMedida>(addUnidadMedidaRequestDTO);
            unidadMedida.Id = Guid.NewGuid();
            unidadMedida.CodigoMedida = codigo;
            unidadMedida.Nombre = addUnidadMedidaRequestDTO.Nombre.Trim();

            await _unidadMedidaRepository.InsertUnidadMedidaAsync(unidadMedida);

            var unidadMedidaDTO = _mapper.Map<UnidadMedidaResponseDTO>(unidadMedida);
            return CreatedAtAction(nameof(GetUnidadMedida), new { codigoMedida = unidadMedida.CodigoMedida }, unidadMedidaDTO);
        }

        // PUT: api/unidadmedida/{codigoMedida}
        [HttpPut("{codigoMedida}")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> UpdateUnidadMedida(string codigoMedida, [FromBody] UpdateUnidadMedidaRequestDTO updateUnidadMedidaRequestDTO)
        {
            var codigo = codigoMedida.Trim().ToUpperInvariant();

            var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo);
            if (unidadMedida == null)
            {
                return Problem(detail: $"No existe ninguna unidad de medida con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            // Solo se actualiza el nombre (el código no se puede cambiar)
            _mapper.Map(updateUnidadMedidaRequestDTO, unidadMedida);
            unidadMedida.Nombre = updateUnidadMedidaRequestDTO.Nombre.Trim();

            await _unidadMedidaRepository.UpdateUnidadMedidaAsync(unidadMedida);

            return Ok(_mapper.Map<UnidadMedidaResponseDTO>(unidadMedida));
        }

        // DELETE: api/unidadmedida/{codigoMedida}
        [HttpDelete("{codigoMedida}")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> DeleteUnidadMedida(string codigoMedida)
        {
            var codigo = codigoMedida.Trim().ToUpperInvariant();

            // La unidad por defecto no se puede borrar
            if (codigo == UnidadPorDefecto)
            {
                return Problem(detail: $"La unidad '{UnidadPorDefecto}' es la unidad de medida por defecto y no se puede eliminar.",
                    statusCode: StatusCodes.Status400BadRequest, title: "Solicitud no válida");
            }

            var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo);
            if (unidadMedida == null)
            {
                return Problem(detail: $"No existe ninguna unidad de medida con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            // No se puede borrar si algún producto la usa
            if (await _unidadMedidaRepository.TieneProductosAsync(codigo))
            {
                return Problem(detail: $"La unidad de medida '{codigo}' la usan uno o más productos y no se puede eliminar.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            await _unidadMedidaRepository.DeleteUnidadMedidaAsync(codigo);

            return NoContent();   // 204: borrada correctamente
        }
    }
}