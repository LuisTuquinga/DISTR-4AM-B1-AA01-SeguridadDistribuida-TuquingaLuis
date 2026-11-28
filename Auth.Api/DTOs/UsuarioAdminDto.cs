namespace Auth.Api.DTOs
{
    public class UsuarioAdminDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class AsignarRolDto
    {
        public string UsuarioId { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    public class CambiarEstadoDto
    {
        public string UsuarioId { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
