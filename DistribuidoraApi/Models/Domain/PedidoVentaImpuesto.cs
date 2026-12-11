using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.Domain
{
    public class PedidoVentaImpuesto
    {
        public Guid Id { get; set; }

        public Guid PedidoVentaId { get; set; }
        public PedidoVenta PedidoVenta { get; set; } = null!;

        [MaxLength(5)]
        public string CodigoIva { get; set; } = string.Empty;

        public decimal BaseImponible { get; set; }      // Σ bases de las líneas con este tipo
        public decimal PorcentajeIva { get; set; }
        public decimal CuotaIva { get; set; }           // Base × %IVA, redondeada al céntimo
        public decimal PorcentajeRecargo { get; set; }
        public decimal CuotaRecargo { get; set; }       // Base × %recargo, redondeada al céntimo
    }
}
