using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddTipoIvaRequestDTO
    {
        [Required(ErrorMessage = "El campo CodigoIva es obligatorio.")]
        [MaxLength(5)]
        public string CodigoIva { get; set; } = string.Empty;   // G, R, SR, EX

        [MaxLength(50)]
        public string Descripcion { get; set; } = string.Empty;

        [Range(0, 100, ErrorMessage = "El campo PorcentajeIva debe estar entre 0 y 100.")]
        public decimal PorcentajeIva { get; set; }        // 21,00
        [Range(0, 100, ErrorMessage = "El campo PorcentajeRecargo debe estar entre 0 y 100.")]
        public decimal PorcentajeRecargo { get; set; }    // 5,20
    }
}
