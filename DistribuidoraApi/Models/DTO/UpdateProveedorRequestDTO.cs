using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class UpdateProveedorRequestDTO
    {
        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [MaxLength(150)]
        public string RazonSocial { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(250)]
        public string? Direccion { get; set; }
    }
}
