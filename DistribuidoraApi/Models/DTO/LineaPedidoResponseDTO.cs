namespace DistribuidoraApi.Models.DTO
{
    public class LineaPedidoResponseDTO
    {
        public string CodigoProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;   // de Producto.Nombre
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal PorcentajeDescuento { get; set; }
        public decimal ImporteBruto { get; set; }
        public decimal ImporteDescuento { get; set; }
        public decimal BaseImponible { get; set; }
        public string CodigoIva { get; set; } = string.Empty;
        public decimal PorcentajeIva { get; set; }
        public decimal PorcentajeRecargo { get; set; }
    }
}
