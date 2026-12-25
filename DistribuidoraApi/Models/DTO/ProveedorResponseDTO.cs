using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Models.DTO
{
    public class ProveedorResponseDTO
    {
        public Guid Id { get; set; }
        public string CodigoProveedor { get; set; } = string.Empty;
        public string NifCif { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public bool Activo { get; set; }
        public RegimenIva RegimenIva { get; set; }
    }
}
