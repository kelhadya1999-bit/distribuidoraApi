using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddUsuarioRequestDTO
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required, MinLength(1, ErrorMessage = "Indica al menos un rol.")]
        public List<string> Roles { get; set; } = new();
    }
}
