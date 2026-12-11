using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.Domain
{
    public class LineaPedidoVenta
    {
        public Guid Id { get; set; }

        // Relación con la cabecera por Id
        public Guid PedidoVentaId { get; set; }
        public PedidoVenta PedidoVenta { get; set; } = null!;

        // Relación con Producto por código
        [MaxLength(20)]
        public string CodigoProducto { get; set; } = string.Empty;
        public Producto Producto { get; set; } = null!;
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }        // copiado del producto
        public decimal PorcentajeDescuento { get; set; }   // % de descuento de la línea

        public decimal ImporteBruto { get; set; }          // Cantidad × PrecioUnitario
        public decimal ImporteDescuento { get; set; }      // Bruto × % descuento
        public decimal BaseImponible { get; set; }         // Bruto − Descuento (importe neto)

        // Impuestos aplicados (copiados al crear la línea)
        [MaxLength(5)]
        public string CodigoIva { get; set; } = string.Empty;
        public TipoIva TipoIva { get; set; } = null!;
        public decimal PorcentajeIva { get; set; }         // 0 si el régimen no lleva IVA
        public decimal PorcentajeRecargo { get; set; }     // 0 si no hay recargo de equivalencia
    }
}
