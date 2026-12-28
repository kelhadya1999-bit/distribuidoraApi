using System.Security.Claims;
using DistribuidoraApi.Authorization;
using DistribuidoraApi.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]   // todo el controller es solo para Admin
    public class UsuarioController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsuarioController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET api/usuario
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();

            var respuesta = new List<UsuarioResponseDTO>();
            foreach (var usuario in usuarios)
            {
                respuesta.Add(await ToDtoAsync(usuario));
            }
            return Ok(respuesta);
        }

        // GET api/usuario/roles
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleManager.Roles
                .Select(r => r.Name!)
                .OrderBy(n => n)
                .ToListAsync();
            return Ok(roles);
        }

        // POST api/usuario
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] AddUsuarioRequestDTO dto)
        {
            var errorRoles = await ValidarRolesAsync(dto.Roles);
            if (errorRoles != null) return errorRoles;

            if (await _userManager.FindByEmailAsync(dto.Email) != null)
            {
                return Problem(detail: $"Ya existe un usuario con el email {dto.Email}.",
                               statusCode: StatusCodes.Status409Conflict, title: "Usuario duplicado");
            }

            var usuario = new IdentityUser { UserName = dto.Email, Email = dto.Email };

            var resultado = await _userManager.CreateAsync(usuario, dto.Password);
            if (!resultado.Succeeded) return ErroresIdentity(resultado);

            resultado = await _userManager.AddToRolesAsync(usuario, dto.Roles);
            if (!resultado.Succeeded) return ErroresIdentity(resultado);

            return Ok(await ToDtoAsync(usuario));
        }

        // PUT api/usuario/{id}/roles
        [HttpPut("{id}/roles")]
        public async Task<IActionResult> CambiarRoles(string id, [FromBody] UpdateUsuarioRolesRequestDTO dto)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                return Problem(detail: "Usuario no encontrado.", statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            var errorRoles = await ValidarRolesAsync(dto.Roles);
            if (errorRoles != null) return errorRoles;

            // Que el admin no se quite a sí mismo el rol Admin y se quede sin acceso
            if (EsUsuarioActual(id) && !dto.Roles.Contains(Roles.Admin))
            {
                return Problem(detail: "No puedes quitarte a ti mismo el rol Admin.",
                               statusCode: StatusCodes.Status400BadRequest, title: "Operación no permitida");
            }

            var rolesActuales = await _userManager.GetRolesAsync(usuario);

            var resultado = await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
            if (!resultado.Succeeded) return ErroresIdentity(resultado);

            resultado = await _userManager.AddToRolesAsync(usuario, dto.Roles);
            if (!resultado.Succeeded) return ErroresIdentity(resultado);

            return Ok(await ToDtoAsync(usuario));
        }

        // POST api/usuario/{id}/bloquear
        [HttpPost("{id}/bloquear")]
        public async Task<IActionResult> Bloquear(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                return Problem(detail: "Usuario no encontrado.", statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            if (EsUsuarioActual(id))
            {
                return Problem(detail: "No puedes bloquearte a ti mismo.",
                               statusCode: StatusCodes.Status400BadRequest, title: "Operación no permitida");
            }

            await _userManager.SetLockoutEnabledAsync(usuario, true);
            await _userManager.SetLockoutEndDateAsync(usuario, DateTimeOffset.MaxValue);
            return NoContent();
        }

        // POST api/usuario/{id}/desbloquear
        [HttpPost("{id}/desbloquear")]
        public async Task<IActionResult> Desbloquear(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                return Problem(detail: "Usuario no encontrado.", statusCode: StatusCodes.Status404NotFound, title: "No encontrado");
            }

            await _userManager.SetLockoutEndDateAsync(usuario, null);
            await _userManager.ResetAccessFailedCountAsync(usuario);
            return NoContent();
        }

        // ── Métodos de apoyo ──

        private async Task<UsuarioResponseDTO> ToDtoAsync(IdentityUser usuario)
        {
            var roles = await _userManager.GetRolesAsync(usuario);
            return new UsuarioResponseDTO
            {
                Id = usuario.Id,
                Email = usuario.Email ?? string.Empty,
                Roles = roles.OrderBy(r => r).ToList(),
                Bloqueado = usuario.LockoutEnd.HasValue && usuario.LockoutEnd > DateTimeOffset.UtcNow
            };
        }

        private async Task<IActionResult?> ValidarRolesAsync(List<string> roles)
        {
            foreach (var rol in roles)
            {
                if (!await _roleManager.RoleExistsAsync(rol))
                {
                    return Problem(detail: $"El rol {rol} no existe.",
                                   statusCode: StatusCodes.Status400BadRequest, title: "Rol no válido");
                }
            }
            return null;
        }

        private bool EsUsuarioActual(string id)
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) == id;
        }

        private IActionResult ErroresIdentity(IdentityResult resultado)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            return ValidationProblem(ModelState);
        }
    }
}