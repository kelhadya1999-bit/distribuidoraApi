using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class UpdateUnidadMedidaRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
    }
}
