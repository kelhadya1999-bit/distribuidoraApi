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
    public class ProveedorController : ControllerBase
    {
        // Inyectar dependencias
        private readonly IProveedorRepository _proveedorRepository;
        private readonly IMapper _mapper;

        public ProveedorController(IProveedorRepository proveedorRepository, IMapper mapper)
        {
            _proveedorRepository = proveedorRepository;
            _mapper = mapper;
        }

        // GET: api/proveedor
        [HttpGet]
        public async Task<IActionResult> GetAllProveedores()
        {
            var proveedores = await _proveedorRepository.GetAllProveedoresAsync();

            // Entidades → DTOs de salida
            var proveedoresDTO = _mapper.Map<List<ProveedorResponseDTO>>(proveedores);
            return Ok(proveedoresDTO);
        }

        // GET: api/proveedor/{codigoProveedor}
        [HttpGet("{codigoProveedor}")]
        public async Task<IActionResult> GetProveedorByCodigo(string codigoProveedor)
        {
            var codigo = codigoProveedor.Trim().ToUpperInvariant();

            var proveedor = await _proveedorRepository.GetProveedorByCodigoAsync(codigo);
            if (proveedor == null)
            {
                return Problem(detail: $"No existe ningún proveedor con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            var proveedorDTO = _mapper.Map<ProveedorResponseDTO>(proveedor);
            return Ok(proveedorDTO);
        }

        // POST: api/proveedor
        [HttpPost]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> AddProveedor([FromBody] AddProveedorRequestDTO addProveedorRequestDTO)
        {
            // Normalizar código y NIF/CIF (mayúsculas, sin espacios ni guiones)
            var codigo = addProveedorRequestDTO.CodigoProveedor.Trim().ToUpperInvariant();
            var nifCif = addProveedorRequestDTO.NifCif.Replace(" ", "").Replace("-", "").ToUpperInvariant();

            // El código no puede estar repetido
            if (await _proveedorRepository.GetProveedorByCodigoAsync(codigo) != null)
            {
                return Problem(detail: $"Ya existe un proveedor con el código '{codigo}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // El NIF/CIF no puede estar repetido
            if (await _proveedorRepository.GetProveedorByNifCifAsync(nifCif) != null)
            {
                return Problem(detail: $"Ya existe un proveedor con el NIF/CIF '{nifCif}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // DTO de entrada → entidad + valores normalizados
            var proveedor = _mapper.Map<Proveedor>(addProveedorRequestDTO);
            proveedor.Id = Guid.NewGuid();
            proveedor.CodigoProveedor = codigo;
            proveedor.NifCif = nifCif;
            proveedor.RazonSocial = addProveedorRequestDTO.RazonSocial.Trim();
            proveedor.Activo = true;

            await _proveedorRepository.AddProveedorAsync(proveedor);

            // Entidad → DTO de salida y 201 Created
            var proveedorDTO = _mapper.Map<ProveedorResponseDTO>(proveedor);
            return CreatedAtAction(nameof(GetProveedorByCodigo), new { codigoProveedor = proveedor.CodigoProveedor }, proveedorDTO);
        }

        // PUT: api/proveedor/{codigoProveedor}
        [HttpPut("{codigoProveedor}")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> UpdateProveedor(string codigoProveedor, [FromBody] UpdateProveedorRequestDTO updateProveedorRequestDTO)
        {
            var codigo = codigoProveedor.Trim().ToUpperInvariant();

            var proveedor = await _proveedorRepository.GetProveedorByCodigoAsync(codigo);
            if (proveedor == null)
            {
                return Problem(detail: $"No existe ningún proveedor con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            // Normalizar el NIF/CIF igual que en el POST
            var nifCif = updateProveedorRequestDTO.NifCif.Replace(" ", "").Replace("-", "").ToUpperInvariant();

            // El NIF/CIF no puede tenerlo OTRO proveedor
            var proveedorConEseNif = await _proveedorRepository.GetProveedorByNifCifAsync(nifCif);
            if (proveedorConEseNif != null && proveedorConEseNif.Id != proveedor.Id)
            {
                return Problem(detail: $"Ya existe otro proveedor con el NIF/CIF '{nifCif}'.",
                    statusCode: StatusCodes.Status409Conflict, title: "Conflicto");
            }

            // DTO → entidad existente (el código no se cambia; el NIF y el estado sí)
            _mapper.Map(updateProveedorRequestDTO, proveedor);
            proveedor.NifCif = nifCif;
            proveedor.RazonSocial = updateProveedorRequestDTO.RazonSocial.Trim();

            await _proveedorRepository.UpdateProveedorAsync(proveedor);

            var proveedorDTO = _mapper.Map<ProveedorResponseDTO>(proveedor);
            return Ok(proveedorDTO);
        }

        // DELETE: api/proveedor/{codigoProveedor}  (baja lógica: Activo = false)
        [HttpDelete("{codigoProveedor}")]
        [Authorize(Roles = Roles.AdminAlmacen)]
        public async Task<IActionResult> DeleteProveedor(string codigoProveedor)
        {
            var codigo = codigoProveedor.Trim().ToUpperInvariant();

            var desactivado = await _proveedorRepository.DesactivarProveedorAsync(codigo);
            if (!desactivado)
            {
                return Problem(detail: $"No existe ningún proveedor con el código '{codigo}'.",
                    statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            return NoContent();   // 204: dado de baja correctamente
        }
    }
}