using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class LineaPedidoVentaRequestDTO
    {
        [Required(ErrorMessage = "El código de producto es obligatorio.")]
        [MaxLength(20)]
        public string CodigoProducto { get; set; } = string.Empty;

        [Range(0.001, 999999.999, ErrorMessage = "La cantidad debe ser mayor que 0.")]
        public decimal Cantidad { get; set; }

        [Range(0, 999999.99, ErrorMessage = "El precio no puede ser negativo.")]
        public decimal? PrecioUnitario { get; set; }      // si no se envía, el precio de venta del producto

        [Range(0, 100, ErrorMessage = "El descuento debe estar entre 0 y 100.")]
        public decimal PorcentajeDescuento { get; set; } = 0;
    }
}