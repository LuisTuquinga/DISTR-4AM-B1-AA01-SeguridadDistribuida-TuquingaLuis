using Microsoft.AspNetCore.Mvc;
using Notificaciones.Api.Data;
using Notificaciones.Api.DTOs;
using Notificaciones.Api.Models;
using Notificaciones.Api.Services;

namespace Notificaciones.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionesController : ControllerBase
    {
        private readonly NotificacionesDbContext _context;
        private readonly EmailService _emailService;
        private readonly IConfiguration _config;
        private readonly ILogger<NotificacionesController> _logger;

        public NotificacionesController(
            NotificacionesDbContext context,
            EmailService emailService,
            IConfiguration config,
            ILogger<NotificacionesController> logger)
        {
            _context = context;
            _emailService = emailService;
            _config = config;
            _logger = logger;
        }

        // POST api/notificaciones/enviar - Solo servicios internos autorizados
        [HttpPost("enviar")]
        public async Task<IActionResult> EnviarCorreo([FromBody] EnvioCorreoDto dto)
        {
            // Verificar API Key interna
            if (!Request.Headers.TryGetValue("X-Api-Key", out var apiKey) || apiKey != _config["ServicioInterno:ApiKey"])
                return Unauthorized(new { mensaje = "No autorizado para usar este servicio." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // No almacenar tokens de recuperación en la bitácora
            var cuerpoRegistro = dto.TipoPlantilla == "recuperacion"
                ? "[Enlace de recuperación enviado - no se registra por seguridad]"
                : dto.Cuerpo.Length > 200 ? dto.Cuerpo[..200] : dto.Cuerpo;

            var registro = new EnvioCorreo
            {
                Destinatario = dto.Destinatario,
                NombreDestinatario = dto.NombreDestinatario,
                Asunto = dto.Asunto,
                TipoPlantilla = dto.TipoPlantilla,
                FechaIntento = DateTime.UtcNow
            };

            var enviado = await _emailService.EnviarAsync(
                dto.Destinatario,
                dto.NombreDestinatario,
                dto.Asunto,
                dto.Cuerpo
            );

            registro.Enviado = enviado;
            if (!enviado)
                registro.ErrorDetalle = "Error al enviar. Ver logs del servidor.";

            _context.EnviosCorreo.Add(registro);
            await _context.SaveChangesAsync();

            if (!enviado)
                return StatusCode(500, new { mensaje = "No se pudo enviar el correo. Se registró el intento." });

            return Ok(new { mensaje = "Correo enviado correctamente.", id = registro.Id });
        }

        // GET api/notificaciones/historial - Para monitoreo interno
        [HttpGet("historial")]
        public async Task<IActionResult> ObtenerHistorial()
        {
            // Verificar API Key interna
            if (!Request.Headers.TryGetValue("X-Api-Key", out var apiKey) || apiKey != _config["ServicioInterno:ApiKey"])
                return Unauthorized(new { mensaje = "No autorizado." });

            var historial = _context.EnviosCorreo
                .OrderByDescending(e => e.FechaIntento)
                .Take(50)
                .Select(e => new
                {
                    e.Id,
                    e.Destinatario,
                    e.Asunto,
                    e.TipoPlantilla,
                    e.Enviado,
                    e.FechaIntento
                })
                .ToList();

            return Ok(historial);
        }
    }
}
