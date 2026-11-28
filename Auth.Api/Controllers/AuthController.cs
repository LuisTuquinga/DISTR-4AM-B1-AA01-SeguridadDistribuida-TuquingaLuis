using Auth.Api.Data;
using Auth.Api.DTOs;
using Auth.Api.Models;
using Auth.Api.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly TokenService _tokenService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly AuthDbContext _context;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            TokenService tokenService,
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            AuthDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _httpClientFactory = httpClientFactory;
            _config = config;
            _context = context;
        }

        // POST api/auth/registro
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existente = await _userManager.FindByEmailAsync(dto.Email);
            if (existente != null)
                return BadRequest(new { mensaje = "El correo ya está registrado." });

            var usuario = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                Activo = true
            };

            var resultado = await _userManager.CreateAsync(usuario, dto.Password);
            if (!resultado.Succeeded)
                return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });

            await _userManager.AddToRoleAsync(usuario, "Cliente");

            // Notificar a Usuarios.Api
            await NotificarUsuariosAsync(usuario);

            // Enviar bienvenida por Notificaciones.Api
            await EnviarCorreoAsync(new EnvioCorreoDto
            {
                Destinatario = usuario.Email!,
                NombreDestinatario = $"{usuario.Nombres} {usuario.Apellidos}",
                Asunto = "Bienvenido al sistema",
                Cuerpo = $"Hola {usuario.Nombres}, tu cuenta fue creada exitosamente.",
                TipoPlantilla = "Bienvenida"
            });

            return Ok(new { mensaje = "Registro exitoso." });
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            if (usuario == null)
                return Unauthorized(new { mensaje = "Credenciales incorrectas." });

            if (!usuario.Activo)
                return Unauthorized(new { mensaje = "La cuenta está desactivada." });

            if (await _userManager.IsLockedOutAsync(usuario))
                return Unauthorized(new { mensaje = "Cuenta bloqueada temporalmente. Intente más tarde." });

            var resultado = await _signInManager.CheckPasswordSignInAsync(usuario, dto.Password, lockoutOnFailure: true);

            if (!resultado.Succeeded)
            {
                if (resultado.IsLockedOut)
                    return Unauthorized(new { mensaje = "Demasiados intentos fallidos. Cuenta bloqueada 10 minutos." });

                return Unauthorized(new { mensaje = "Credenciales incorrectas." });
            }

            var token = await _tokenService.GenerarTokenAsync(usuario);
            return Ok(new { token });
        }

        // POST api/auth/recuperar-password
        [HttpPost("recuperar-password")]
        public async Task<IActionResult> RecuperarPassword([FromBody] RecuperarPasswordDto dto)
        {
            // Respuesta genérica para no revelar si el correo existe
            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            if (usuario != null && usuario.Activo)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
                var enlace = $"{_config["App:BaseUrl"]}/reset?email={Uri.EscapeDataString(dto.Email)}&token={Uri.EscapeDataString(token)}";

                await EnviarCorreoAsync(new EnvioCorreoDto
                {
                    Destinatario = usuario.Email!,
                    NombreDestinatario = $"{usuario.Nombres} {usuario.Apellidos}",
                    Asunto = "Recuperación de contraseña",
                    Cuerpo = $"Use el siguiente enlace para restablecer su contraseña: {enlace}",
                    TipoPlantilla = "RecuperacionPassword"
                });
            }

            return Ok(new { mensaje = "Si el correo está registrado, recibirá instrucciones en breve." });
        }

        // POST api/auth/restablecer-password
        [HttpPost("restablecer-password")]
        public async Task<IActionResult> RestablecerPassword([FromBody] RestablecerPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            if (usuario == null)
                return BadRequest(new { mensaje = "Solicitud inválida." });

            var resultado = await _userManager.ResetPasswordAsync(usuario, dto.Token, dto.NuevoPassword);
            if (!resultado.Succeeded)
                return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });

            return Ok(new { mensaje = "Contraseña restablecida correctamente." });
        }

        // POST api/auth/cambiar-password
        [Authorize]
        [HttpPost("cambiar-password")]
        public async Task<IActionResult> CambiarPassword([FromBody] CambiarPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var usuario = await _userManager.FindByIdAsync(usuarioId!);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            var resultado = await _userManager.ChangePasswordAsync(usuario, dto.PasswordActual, dto.NuevoPassword);
            if (!resultado.Succeeded)
                return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });

            return Ok(new { mensaje = "Contraseña actualizada correctamente." });
        }

        // POST api/auth/google
        [HttpPost("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthDto dto)
        {
            GoogleJsonWebSignature.Payload? payload;
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { _config["Google:ClientId"]! }
                };
                payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken, settings);
            }
            catch
            {
                return Unauthorized(new { mensaje = "Token de Google inválido." });
            }

            var usuario = await _userManager.FindByEmailAsync(payload.Email);
            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = payload.Email,
                    Email = payload.Email,
                    Nombres = payload.GivenName ?? string.Empty,
                    Apellidos = payload.FamilyName ?? string.Empty,
                    EmailConfirmed = true,
                    Activo = true
                };
                var resultado = await _userManager.CreateAsync(usuario);
                if (!resultado.Succeeded)
                    return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });

                await _userManager.AddToRoleAsync(usuario, "Cliente");
                await NotificarUsuariosAsync(usuario);
            }

            if (!usuario.Activo)
                return Unauthorized(new { mensaje = "La cuenta está desactivada." });

            // Registrar identidad externa si no existe
            var identidadExiste = _context.IdentidadesExternas
                .Any(i => i.Proveedor == "Google" && i.ProveedorId == payload.Subject);

            if (!identidadExiste)
            {
                _context.IdentidadesExternas.Add(new IdentidadExterna
                {
                    UsuarioId = usuario.Id,
                    Proveedor = "Google",
                    ProveedorId = payload.Subject,
                    Email = payload.Email
                });
                await _context.SaveChangesAsync();
            }

            var token = await _tokenService.GenerarTokenAsync(usuario);
            return Ok(new { token });
        }

        // Comunicación interna con Usuarios.Api
        private async Task NotificarUsuariosAsync(ApplicationUser usuario)
        {
            try
            {
                var cliente = _httpClientFactory.CreateClient("UsuariosApi");
                var apiKey = _config["ServicioInterno:ApiKey"];
                var request = new HttpRequestMessage(HttpMethod.Post, "api/usuarios/interno/crear-perfil");
                request.Headers.Add("X-Api-Key", apiKey);
                request.Content = JsonContent.Create(new PerfilInternoDto
                {
                    UsuarioId = usuario.Id,
                    Nombres = usuario.Nombres,
                    Apellidos = usuario.Apellidos,
                    Email = usuario.Email!
                });
                await cliente.SendAsync(request);
            }
            catch
            {
                // No bloquear el flujo si Usuarios.Api no está disponible
            }
        }

        // Comunicación interna con Notificaciones.Api
        private async Task EnviarCorreoAsync(EnvioCorreoDto dto)
        {
            try
            {
                var cliente = _httpClientFactory.CreateClient("NotificacionesApi");
                var apiKey = _config["ServicioInterno:ApiKey"];
                var request = new HttpRequestMessage(HttpMethod.Post, "api/notificaciones/enviar-correo");
                request.Headers.Add("X-Api-Key", apiKey);
                request.Content = JsonContent.Create(dto);
                await cliente.SendAsync(request);
            }
            catch
            {
                // No bloquear el flujo si Notificaciones.Api no está disponible
            }
        }
    }
}
