using DistribuidoraApi.Models.DTO;
using DistribuidoraApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DistribuidoraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ITokenService _tokenService;

        public AuthController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _tokenService = tokenService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            var usuario = await _userManager.FindByEmailAsync(loginRequestDTO.Email);

            if (await _userManager.IsLockedOutAsync(usuario))
            {
                return Problem(detail: "El usuario está bloqueado. Contacta con el administrador.",
                               statusCode: StatusCodes.Status403Forbidden, title: "Usuario bloqueado");
            }

            // Mismo mensaje si no existe el usuario o la contraseña es incorrecta:
            // así no se revela qué emails están registrados
            if (usuario == null || !await _userManager.CheckPasswordAsync(usuario, loginRequestDTO.Password))
            {
                return Problem(detail: "Email o contraseña incorrectos.",
                    statusCode: StatusCodes.Status401Unauthorized, title: "No autorizado");
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            var (token, expira) = _tokenService.CrearToken(usuario, roles);

            return Ok(new LoginResponseDTO
            {
                Token = token,
                Expira = expira,
                Email = usuario.Email ?? string.Empty,
                Roles = roles.ToList()
            });
        }

        // POST: api/auth/registrar  (en la 5c se protegerá para que solo pueda usarlo el Admin)
        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroRequestDTO registroRequestDTO)
        {
            // Todos los roles indicados deben existir
            foreach (var rol in registroRequestDTO.Roles)
            {
                if (!await _roleManager.RoleExistsAsync(rol))
                {
                    return Problem(detail: $"El rol '{rol}' no existe.",
                        statusCode: StatusCodes.Status400BadRequest, title: "Solicitud no válida");
                }
            }

            var usuario = new IdentityUser
            {
                UserName = registroRequestDTO.Email,
                Email = registroRequestDTO.Email
            };

            // Crea el usuario y guarda la contraseña cifrada (hash)
            var resultado = await _userManager.CreateAsync(usuario, registroRequestDTO.Password);
            if (!resultado.Succeeded)
            {
                // Errores de Identity: email repetido, contraseña que no cumple las reglas...
                var errores = string.Join(" ", resultado.Errors.Select(e => e.Description));
                return Problem(detail: errores, statusCode: StatusCodes.Status400BadRequest, title: "Solicitud no válida");
            }

            await _userManager.AddToRolesAsync(usuario, registroRequestDTO.Roles);

            return StatusCode(StatusCodes.Status201Created, new { usuario.Email, Roles = registroRequestDTO.Roles });
        }
    }
}