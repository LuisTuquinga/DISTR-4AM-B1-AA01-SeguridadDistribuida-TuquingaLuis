namespace Auth.Api.DTOs
{
    public class EnvioCorreoDto
    {
        public string Destinatario { get; set; } = string.Empty;
        public string NombreDestinatario { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Cuerpo { get; set; } = string.Empty;
        public string TipoPlantilla { get; set; } = string.Empty;
    }
}
