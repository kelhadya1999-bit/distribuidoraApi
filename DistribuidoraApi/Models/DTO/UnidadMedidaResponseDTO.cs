using System.ComponentModel.DataAnnotations;
namespace DistribuidoraApi.Models.DTO
{
    public class UnidadMedidaResponseDTO
    {
        public Guid Id { get; set; }
        public string CodigoMedida { get; set; } = string.Empty;
        public string Nombre { get; set; }
    }
}
