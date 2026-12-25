using DistribuidoraApi.Models.Domain;
using DistribuidoraApi.Validations;
using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddProveedorRequestDTO
    {
        [Required(ErrorMessage = "El código es obligatorio.")]
        [MaxLength(20, ErrorMessage = "El código no puede superar 20 caracteres.")]
        public string CodigoProveedor { get; set; } = string.Empty;

        [Required(ErrorMessage = "El NIF/CIF es obligatorio.")]
        [MaxLength(15)]
        [ValidationCifDni]
        public string NifCif { get; set; } = string.Empty;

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

        public RegimenIva RegimenIva { get; set; } = RegimenIva.General;
    }
}
