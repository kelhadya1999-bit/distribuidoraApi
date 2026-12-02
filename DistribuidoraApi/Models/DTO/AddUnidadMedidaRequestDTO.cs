using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class AddUnidadMedidaRequestDTO
    {
        [Required]
        [MaxLength(10)]
        public string CodigoMedida { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
    }
}
