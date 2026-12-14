using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddPedidoCompraRequestDTO
    {
        [Required(ErrorMessage = "El proveedor es obligatorio.")]
        [MaxLength(20)]
        public string CodigoProveedor { get; set; } = string.Empty;

        public DateTime? Fecha { get; set; }          // si no se envía, hoy

        [MaxLength(500)]
        public string? Observaciones { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "El pedido debe tener al menos una línea.")]
        public List<LineaPedidoCompraRequestDTO> Lineas { get; set; } = new();
    }
}
