using System.ComponentModel.DataAnnotations;

namespace Notificaciones.Api.DTOs
{
    public class EnvioCorreoDto
    {
        [Required]
        [EmailAddress]
        public string Destinatario { get; set; } = string.Empty;

        [Required]
        public string NombreDestinatario { get; set; } = string.Empty;

        [Required]
        public string Asunto { get; set; } = string.Empty;

        [Required]
        public string Cuerpo { get; set; } = string.Empty;

        public string TipoPlantilla { get; set; } = "general";
    }
}
