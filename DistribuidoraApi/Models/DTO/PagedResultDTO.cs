namespace DistribuidoraApi.Models.DTO
{
    //la clase es genérica (<T>), así que te servirá para productos, clientes, pedidos…
    public class PagedResultDTO<T>
    {
        public List<T> Items { get; set; } = new();
        public int Pagina { get; set; }
        public int TamanoPagina { get; set; }
        public int TotalRegistros { get; set; }

        // Se calcula a partir de los anteriores
        public int TotalPaginas => (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);
    }
}