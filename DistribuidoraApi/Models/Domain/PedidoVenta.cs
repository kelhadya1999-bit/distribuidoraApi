using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.Domain
{
    public class PedidoVenta
    {
        public Guid Id { get; set; }

        [MaxLength(20)]
        public string Numero { get; set; } = string.Empty;          // PV-2026-0001

        public DateTime Fecha { get; set; }
        public EstadoPedido Estado { get; set; } = EstadoPedido.Borrador;

        [MaxLength(500)]
        public string? Observaciones { get; set; }

        // Relación con Cliente por código
        [MaxLength(20)]
        public string CodigoCliente { get; set; } = string.Empty;
        public Cliente Cliente { get; set; } = null!;

        // Líneas del pedido
        public ICollection<LineaPedidoVenta> Lineas { get; set; } = new List<LineaPedidoVenta>();

        public RegimenIva RegimenIva { get; set; }         // copiado del cliente al crear el pedido

        public decimal ImporteBruto { get; set; }          // Σ bruto de las líneas
        public decimal ImporteDescuento { get; set; }      // Σ descuentos
        public decimal BaseImponible { get; set; }         // Σ bases (importe neto)
        public decimal CuotaIva { get; set; }              // Σ cuotas IVA del desglose
        public decimal CuotaRecargo { get; set; }          // Σ cuotas recargo del desglose
        public decimal ImporteLiquido { get; set; }        // Base + Cuota IVA + Cuota recargo

        public ICollection<PedidoVentaImpuesto> Impuestos { get; set; } = new List<PedidoVentaImpuesto>();
    }
}
