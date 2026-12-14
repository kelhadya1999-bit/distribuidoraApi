namespace DistribuidoraApi.Models.DTO
{
    public class PedidoImpuestoResponseDTO
    {
        public string CodigoIva { get; set; } = string.Empty;
        public decimal BaseImponible { get; set; }
        public decimal PorcentajeIva { get; set; }
        public decimal CuotaIva { get; set; }
        public decimal PorcentajeRecargo { get; set; }
        public decimal CuotaRecargo { get; set; }
    }
}
