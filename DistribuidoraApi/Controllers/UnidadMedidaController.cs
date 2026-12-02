using AutoMapper;
using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnidadMedidaController : ControllerBase
    {
        private readonly IUnidadMedidaRepository _unidadMedidaRepository;
        private readonly IMapper _mapper;

        public UnidadMedidaController(IUnidadMedidaRepository unidadMedidaRepository, IMapper mapper)
        {
            _unidadMedidaRepository = unidadMedidaRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetUnidadMedidas()
        {
            var unidadMedidas = await _unidadMedidaRepository.GetAllUnidadesMedidaAsync();
            var unidadMedidasDTO = unidadMedidas.Select(u => _mapper.Map<UnidadMedidaResponseDTO>(u));
            return Ok(unidadMedidasDTO);
        }

        [HttpGet("{codigoMedida}")]
        public async Task<IActionResult> GetUnidadMedida(string codigoMedida)
        {
            var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigoMedida);
            if (unidadMedida == null)
            {
                return NotFound();
            }
            var unidadMedidaDTO = _mapper.Map<UnidadMedidaResponseDTO>(unidadMedida);
            return Ok(unidadMedidaDTO);
        }
        [HttpPost]
        public async Task<IActionResult> AddUnidadMedida(AddUnidadMedidaRequestDTO addUnidadMedidaRequestDTO)
        {
            // Normalizar el código (mayúsculas, sin espacios)
            var codigo = addUnidadMedidaRequestDTO.CodigoMedida.Trim().ToUpperInvariant();

            // El código no puede estar repetido
            if (await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo) != null)
            {
                return Conflict($"Ya existe una unidad de medida con el código '{codigo}'.");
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
        public async Task<IActionResult> UpdateUnidadMedida(string codigoMedida, UpdateUnidadMedidaRequestDTO updateUnidadMedidaRequestDTO)
        {
            // Normalizar el código de la URL
            var codigo = codigoMedida.Trim().ToUpperInvariant();

            // Comprobar que existe
            var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo);
            if (unidadMedida == null)
            {
                return NotFound($"No existe ninguna unidad de medida con el código '{codigo}'.");
            }

            // Solo se actualiza el nombre (el código no se puede cambiar)
            _mapper.Map(updateUnidadMedidaRequestDTO, unidadMedida);
            unidadMedida.Nombre = updateUnidadMedidaRequestDTO.Nombre.Trim();

            await _unidadMedidaRepository.UpdateUnidadMedidaAsync(unidadMedida);

            // Devolver la unidad actualizada (igual que en productos y categorías)
            var unidadMedidaDTO = _mapper.Map<UnidadMedidaResponseDTO>(unidadMedida);
            return Ok(unidadMedidaDTO);
        }

        // DELETE: api/unidadmedida/{codigoMedida}
        [HttpDelete("{codigoMedida}")]
        public async Task<IActionResult> DeleteUnidadMedida(string codigoMedida)
        {
            // Normalizar el código de la URL
            var codigo = codigoMedida.Trim().ToUpperInvariant();

            // La unidad por defecto no se puede borrar
            if (codigo == "UD")
            {
                return BadRequest("La unidad 'UD' es la unidad de medida por defecto y no se puede eliminar.");
            }

            // Comprobar que existe
            var unidadMedida = await _unidadMedidaRepository.GetUnidadMedidaByCodigoAsync(codigo);
            if (unidadMedida == null)
            {
                return NotFound($"No existe ninguna unidad de medida con el código '{codigo}'.");
            }

            // No se puede borrar si algún producto la usa
            if (await _unidadMedidaRepository.TieneProductosAsync(codigo))
            {
                return Conflict($"La unidad de medida '{codigo}' la usan uno o más productos y no se puede eliminar.");
            }

            await _unidadMedidaRepository.DeleteUnidadMedidaAsync(codigo);

            return NoContent();   // 204: borrada correctamente
        }
    }
}
