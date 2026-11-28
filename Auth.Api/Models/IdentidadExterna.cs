namespace Auth.Api.Models
{
    // Vinculacion con proveedores externos como Google
    public class IdentidadExterna
    {
        public int Id { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public string Proveedor { get; set; } = string.Empty;
        public string ProveedorId { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime FechaVinculacion { get; set; } = DateTime.UtcNow;
    }
}
