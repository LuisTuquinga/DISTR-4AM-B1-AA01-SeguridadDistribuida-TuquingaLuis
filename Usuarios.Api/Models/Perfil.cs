namespace Usuarios.Api.Models
{
    public class Perfil
    {
        public int Id { get; set; }
        // UsuarioId compartido con AuthDB (sin FK entre bases de datos)
        public string UsuarioId { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Ciudad { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }
    }
}
