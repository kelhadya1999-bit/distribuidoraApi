using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Models.DTO
{
    public class ClienteResponseDTO
    {
        public Guid Id { get; set; }
        public string CodigoCliente { get; set; }
        public string NifCif { get; set; }
        public string RazonSocial { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public bool Activo { get; set; }
        public RegimenIva RegimenIva { get; set; }
    }
}
