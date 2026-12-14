using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddPedidoVentaRequestDTO
    {
        [Required(ErrorMessage = "El cliente es obligatorio.")]
        [MaxLength(20)]
        public string CodigoCliente { get; set; } = string.Empty;

        public DateTime? Fecha { get; set; }          // si no se envía, hoy

        [MaxLength(500)]
        public string? Observaciones { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "El pedido debe tener al menos una línea.")]
        public List<LineaPedidoVentaRequestDTO> Lineas { get; set; } = new();
    }
}
