using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Validations;
using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddClienteRequestDTO
    {
        [Required]
        [MaxLength(20)]
        public string CodigoCliente { get; set; }

        [Required(ErrorMessage = "El NIF/CIF es obligatorio.")]
        [MaxLength(15)]
        [ValidationCifDni]
        public string NifCif { get; set; } = string.Empty;

        [MaxLength(150)]
        public string RazonSocial { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(250)]
        public string? Direccion { get; set; }

        public bool Activo { get; set; } = true;
        public RegimenIva RegimenIva { get; set; } = RegimenIva.General;
    }
}
