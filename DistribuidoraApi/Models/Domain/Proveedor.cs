using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.Domain
{
    public class Proveedor
    {
        public Guid Id { get; set; }

        [MaxLength(20)]
        public string CodigoProveedor { get; set; } = string.Empty;

        [MaxLength(9)]
        public string NifCif { get; set; } = string.Empty;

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

        public ICollection<PedidoCompra> PedidosCompra { get; set; } = new List<PedidoCompra>();
    }
}
