using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.Domain
{
    public class MovimientoStock
    {
        public Guid Id { get; set; }

        public DateTime Fecha { get; set; }
        public TipoMovimiento Tipo { get; set; }      // Entrada o Salida
        public decimal Cantidad { get; set; }         // siempre positiva; el Tipo indica si suma o resta

        [MaxLength(200)]
        public string? Concepto { get; set; }         // "Confirmación PV-2026-0001"

        // Producto afectado (por código)
        [MaxLength(20)]
        public string CodigoProducto { get; set; } = string.Empty;
        public Producto Producto { get; set; } = null!;

        // Origen del movimiento: solo uno de los dos tendrá valor
        public Guid? PedidoVentaId { get; set; }
        public PedidoVenta? PedidoVenta { get; set; }

        public Guid? PedidoCompraId { get; set; }
        public PedidoCompra? PedidoCompra { get; set; }
    }
}
