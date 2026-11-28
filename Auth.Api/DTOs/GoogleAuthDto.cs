using System.ComponentModel.DataAnnotations;

namespace Auth.Api.DTOs
{
    public class GoogleAuthDto
    {
        [Required]
        public string IdToken { get; set; } = string.Empty;
    }
}
