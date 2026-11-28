namespace Notificaciones.Api.Models
{
    public class PlantillaCorreo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Asunto { get; set; } = string.Empty;
        public string Cuerpo { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;
    }
}
