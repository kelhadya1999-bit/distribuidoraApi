using System.ComponentModel.DataAnnotations;

namespace DistribuidoraApi.Models.DTO
{
    public class ProductoQueryParameters
    {
        //parámetos de búsqueda, ordenación y paginación de productos
        public string? Buscar { get; set; }
        public string? CodigoCategoria { get; set; }
        public bool SoloActivos { get; set; } = true;
        public bool BajoMinimos { get; set; } = false;

        public string? OrdenarPor { get; set; }        // codigo, nombre, precio, stock
        public bool Ascendente { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "La página debe ser 1 o mayor.")]
        public int Pagina { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
        public int TamanoPagina { get; set; } = 20;
    }
}
