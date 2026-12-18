using DistribuidoraApi.Models.Domain;

namespace DistribuidoraApi.Models.DTO
{
    public class MovimientoStockResponseDTO
    {
        public DateTime Fecha { get; set; }
        public TipoMovimiento Tipo { get; set; }      // "Entrada" o "Salida"
        public decimal Cantidad { get; set; }
        public string? Concepto { get; set; }         // "Recepción PC-2026-000001"
        public string CodigoProducto { get; set; } = string.Empty;
    }
}
