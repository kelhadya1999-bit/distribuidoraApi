using AutoMapper;
using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoIvaController : ControllerBase
    {
        // Inyección del repositorio de tipos de IVA y de AutoMapper
        private readonly ITipoIvaRepository _tipoIvaRepository;
        private readonly IMapper _mapper;

        // Tipo de IVA por defecto de los productos: no se puede borrar
        private const string TipoIvaPorDefecto = "G";

        public TipoIvaController(ITipoIvaRepository tipoIvaRepository, IMapper mapper)
        {
            _tipoIvaRepository = tipoIvaRepository;
            _mapper = mapper;
        }

        // GET: api/tipoiva
        [HttpGet]
        public async Task<IActionResult> GetAllTipoIva()
        {
            var tiposIva = await _tipoIvaRepository.GetAllTipoIvaAsync();
            return Ok(_mapper.Map<List<TipoIvaResponseDTO>>(tiposIva));
        }

        // GET: api/tipoiva/{codigoIva}
        [HttpGet("{codigoIva}")]
        public async Task<IActionResult> GetTipoIvaByCodigo(string codigoIva)
        {
            var codigo = codigoIva.Trim().ToUpperInvariant();

            var tipoIva = await _tipoIvaRepository.GetTipoIvaByCodigoAsync(codigo);
            if (tipoIva == null)
            {
                return NotFound($"No existe ningún tipo de IVA con el código '{codigo}'.");
            }

            return Ok(_mapper.Map<TipoIvaResponseDTO>(tipoIva));
        }

        // POST: api/tipoiva
        [HttpPost]
        public async Task<IActionResult> AddTipoIva([FromBody] AddTipoIvaRequestDTO addTipoIvaRequestDTO)
        {
            var codigo = addTipoIvaRequestDTO.CodigoIva.Trim().ToUpperInvariant();

            // El código no puede estar repetido
            if (await _tipoIvaRepository.GetTipoIvaByCodigoAsync(codigo) != null)
            {
                return Conflict($"Ya existe un tipo de IVA con el código '{codigo}'.");
            }

            // DTO de entrada → entidad + valores normalizados
            var tipoIva = _mapper.Map<TipoIva>(addTipoIvaRequestDTO);
            tipoIva.Id = Guid.NewGuid();
            tipoIva.CodigoIva = codigo;
            tipoIva.Descripcion = addTipoIvaRequestDTO.Descripcion.Trim();

            await _tipoIvaRepository.AddTipoIvaAsync(tipoIva);

            var tipoIvaDTO = _mapper.Map<TipoIvaResponseDTO>(tipoIva);
            return CreatedAtAction(nameof(GetTipoIvaByCodigo), new { codigoIva = tipoIva.CodigoIva }, tipoIvaDTO);
        }

        // PUT: api/tipoiva/{codigoIva}
        [HttpPut("{codigoIva}")]
        public async Task<IActionResult> UpdateTipoIva(string codigoIva, [FromBody] UpdateTipoIvaRequestDTO updateTipoIvaRequestDTO)
        {
            var codigo = codigoIva.Trim().ToUpperInvariant();

            var tipoIva = await _tipoIvaRepository.GetTipoIvaByCodigoAsync(codigo);
            if (tipoIva == null)
            {
                return NotFound($"No existe ningún tipo de IVA con el código '{codigo}'.");
            }

            // Se modifica el objeto que YA está cargado (el código no se cambia)
            _mapper.Map(updateTipoIvaRequestDTO, tipoIva);
            tipoIva.Descripcion = updateTipoIvaRequestDTO.Descripcion.Trim();

            await _tipoIvaRepository.UpdateTipoIvaAsync(tipoIva);

            return Ok(_mapper.Map<TipoIvaResponseDTO>(tipoIva));
        }

        // DELETE: api/tipoiva/{codigoIva}
        [HttpDelete("{codigoIva}")]
        public async Task<IActionResult> DeleteTipoIva(string codigoIva)
        {
            var codigo = codigoIva.Trim().ToUpperInvariant();

            // El tipo por defecto no se puede borrar
            if (codigo == TipoIvaPorDefecto)
            {
                return BadRequest($"El tipo de IVA '{TipoIvaPorDefecto}' es el tipo por defecto y no se puede eliminar.");
            }

            var tipoIva = await _tipoIvaRepository.GetTipoIvaByCodigoAsync(codigo);
            if (tipoIva == null)
            {
                return NotFound($"No existe ningún tipo de IVA con el código '{codigo}'.");
            }

            // No se puede borrar si algún producto lo usa
            if (await _tipoIvaRepository.HasProductosAsync(codigo))
            {
                return Conflict($"El tipo de IVA '{codigo}' lo usan uno o más productos y no se puede eliminar.");
            }

            await _tipoIvaRepository.DeleteTipoIvaAsync(tipoIva);
            return NoContent();
        }
    }
}