using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class TipoIvaResponseDTO
    {
        public Guid Id { get; set; }

        [MaxLength(5)]
        public string CodigoIva { get; set; } = string.Empty;   // G, R, SR, EX

        [MaxLength(50)]
        public string Descripcion { get; set; } = string.Empty;

        public decimal PorcentajeIva { get; set; }        // 21,00
        public decimal PorcentajeRecargo { get; set; }    // 5,20
    }
}
