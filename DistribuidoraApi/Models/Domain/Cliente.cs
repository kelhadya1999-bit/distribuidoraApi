using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.Domain
{
    public class Cliente
    {
        public Guid Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string CodigoCliente { get; set; }

        [Required]

        [MaxLength(9)]
        [RegularExpression(@"^\d{8}[A-Za-z]$")]
        public string NifCif { get; set; }

        [MaxLength(150)]
        public string RazonSocial { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(250)]
        public string? Direccion { get; set; }

        public bool Activo { get; set; } = true;

        public RegimenIva RegimenIva { get; set; } = RegimenIva.General;

        public ICollection<PedidoVenta> PedidosVenta { get; set; } = new List<PedidoVenta>();
    }
}
