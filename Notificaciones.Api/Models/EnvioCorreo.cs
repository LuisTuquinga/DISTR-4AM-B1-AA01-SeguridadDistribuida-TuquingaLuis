namespace Notificaciones.Api.Models
{
    public class EnvioCorreo
    {
        public int Id { get; set; }
        public string Destinatario { get; set; } = string.Empty;
        public string NombreDestinatario { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        // No guardamos el cuerpo completo si contiene tokens
        public string TipoPlantilla { get; set; } = string.Empty;
        public bool Enviado { get; set; }
        public string? ErrorDetalle { get; set; }
        public DateTime FechaIntento { get; set; } = DateTime.UtcNow;
    }
}
