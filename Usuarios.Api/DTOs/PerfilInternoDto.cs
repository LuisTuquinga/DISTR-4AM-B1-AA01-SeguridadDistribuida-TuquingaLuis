using System.ComponentModel.DataAnnotations;

namespace Usuarios.Api.DTOs
{
    // DTO que recibe de Auth.Api para crear el perfil
    public class PerfilInternoDto
    {
        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        [Required]
        public string Nombres { get; set; } = string.Empty;
        [Required]
        public string Apellidos { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
