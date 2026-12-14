using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Models.DTO
{
    public class PedidoCompraResponseDTO
    {
        public Guid Id { get; set; }
        public string Numero { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public EstadoPedido Estado { get; set; }

        public string CodigoProveedor { get; set; } = string.Empty;
        public string RazonSocialProveedor { get; set; } = string.Empty;   // de Proveedor.RazonSocial
        public RegimenIva RegimenIva { get; set; }
        public string? Observaciones { get; set; }

        public decimal ImporteBruto { get; set; }
        public decimal ImporteDescuento { get; set; }
        public decimal BaseImponible { get; set; }
        public decimal CuotaIva { get; set; }
        public decimal CuotaRecargo { get; set; }
        public decimal ImporteLiquido { get; set; }

        public List<LineaPedidoResponseDTO> Lineas { get; set; } = new();
        public List<PedidoImpuestoResponseDTO> Impuestos { get; set; } = new();
    }
}
