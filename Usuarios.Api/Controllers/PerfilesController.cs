using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Usuarios.Api.Data;
using Usuarios.Api.DTOs;
using Usuarios.Api.Models;

namespace Usuarios.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PerfilesController : ControllerBase
    {
        private readonly UsuariosDbContext _context;
        private readonly IConfiguration _config;

        public PerfilesController(UsuariosDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Endpoint interno llamado por Auth.Api para crear perfil (protegido por API Key)
        [HttpPost("interno")]
        public async Task<IActionResult> CrearPerfilInterno([FromBody] PerfilInternoDto dto)
        {
            // Verificar API Key interna
            if (!Request.Headers.TryGetValue("X-Api-Key", out var apiKey) || apiKey != _config["ServicioInterno:ApiKey"])
                return Unauthorized(new { mensaje = "No autorizado." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existe = await _context.Perfiles.AnyAsync(p => p.UsuarioId == dto.UsuarioId);
            if (existe)
                return Conflict(new { mensaje = "El perfil ya existe." });

            var perfil = new Perfil
            {
                UsuarioId = dto.UsuarioId,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Email = dto.Email,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Perfiles.Add(perfil);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerPerfil), new { usuarioId = perfil.UsuarioId }, perfil);
        }

        // GET api/perfiles/{usuarioId} - Solo el dueño o un admin pueden ver el perfil
        [HttpGet("{usuarioId}")]
        [Authorize]
        public async Task<IActionResult> ObtenerPerfil(string usuarioId)
        {
            var usuarioActualId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var esAdmin = User.IsInRole("Administrador");

            // Solo el dueño del perfil o un administrador pueden acceder
            if (usuarioActualId != usuarioId && !esAdmin)
                return StatusCode(403, new { mensaje = "No tiene permiso para ver este perfil." });

            var perfil = await _context.Perfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (perfil == null)
                return NotFound(new { mensaje = "Perfil no encontrado." });

            return Ok(perfil);
        }

        // GET api/perfiles/mio - El usuario autenticado ve su propio perfil
        [HttpGet("mio")]
        [Authorize]
        public async Task<IActionResult> ObtenerMiPerfil()
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var perfil = await _context.Perfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (perfil == null)
                return NotFound(new { mensaje = "Perfil no encontrado." });

            return Ok(perfil);
        }

        // PUT api/perfiles/mio - El usuario actualiza su propio perfil
        [HttpPut("mio")]
        [Authorize]
        public async Task<IActionResult> ActualizarMiPerfil([FromBody] ActualizarPerfilDto dto)
        {
            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var perfil = await _context.Perfiles.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (perfil == null)
                return NotFound(new { mensaje = "Perfil no encontrado." });

            // Registrar cambios en historial
            var cambios = new List<HistorialCambio>();
            if (dto.Telefono != null && dto.Telefono != perfil.Telefono)
                cambios.Add(new HistorialCambio { UsuarioId = usuarioId!, Campo = "Telefono", ValorAnterior = perfil.Telefono, ValorNuevo = dto.Telefono });
            if (dto.Ciudad != null && dto.Ciudad != perfil.Ciudad)
                cambios.Add(new HistorialCambio { UsuarioId = usuarioId!, Campo = "Ciudad", ValorAnterior = perfil.Ciudad, ValorNuevo = dto.Ciudad });
            if (dto.Direccion != null && dto.Direccion != perfil.Direccion)
                cambios.Add(new HistorialCambio { UsuarioId = usuarioId!, Campo = "Direccion", ValorAnterior = perfil.Direccion, ValorNuevo = dto.Direccion });

            perfil.Telefono = dto.Telefono ?? perfil.Telefono;
            perfil.Ciudad = dto.Ciudad ?? perfil.Ciudad;
            perfil.Direccion = dto.Direccion ?? perfil.Direccion;
            perfil.FechaModificacion = DateTime.UtcNow;

            _context.HistorialCambios.AddRange(cambios);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Perfil actualizado.", perfil });
        }

        // GET api/perfiles - Solo administrador puede listar todos los perfiles
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ListarPerfiles()
        {
            var perfiles = await _context.Perfiles.AsNoTracking().ToListAsync();
            return Ok(perfiles);
        }
    }
}
