namespace DistribuidoraApi.Models.DTO
{
    public class UsuarioResponseDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool Bloqueado { get; set; }
    }
}
