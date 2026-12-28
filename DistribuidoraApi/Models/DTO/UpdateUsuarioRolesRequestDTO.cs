using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class UpdateUsuarioRolesRequestDTO
    {
        [Required, MinLength(1, ErrorMessage = "Indica al menos un rol.")]
        public List<string> Roles { get; set; } = new();
    }
}
