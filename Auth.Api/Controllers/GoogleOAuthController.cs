using Auth.Api.Data;
using Auth.Api.DTOs;
using Auth.Api.Models;
using Auth.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auth.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class GoogleOAuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly TokenService _tokenService;
        private readonly AuthDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public GoogleOAuthController(
            UserManager<ApplicationUser> userManager,
            TokenService tokenService,
            AuthDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration config)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        // GET api/auth/google-login
        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var propiedades = new AuthenticationProperties
            {
                RedirectUri = Url.Action(nameof(GoogleCallback))
            };
            return Challenge(propiedades, GoogleDefaults.AuthenticationScheme);
        }

        // GET api/auth/google-callback
        [HttpGet("google-callback")]
        public async Task<IActionResult> GoogleCallback()
        {
            var resultado = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);
            if (!resultado.Succeeded)
                return Content("<h3>Error al autenticar con Google.</h3>", "text/html");

            var claims = resultado.Principal.Claims.ToList();
            var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var googleId = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            var nombres = claims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value ?? string.Empty;
            var apellidos = claims.FirstOrDefault(c => c.Type == ClaimTypes.Surname)?.Value ?? string.Empty;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(googleId))
                return Content("<h3>No se pudo obtener la información del usuario de Google.</h3>", "text/html");

            var usuario = await _userManager.FindByEmailAsync(email);
            if (usuario == null)
            {
                usuario = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    Nombres = nombres,
                    Apellidos = apellidos,
                    EmailConfirmed = true,
                    Activo = true
                };
                var creado = await _userManager.CreateAsync(usuario);
                if (!creado.Succeeded)
                    return Content("<h3>No se pudo crear el usuario.</h3>", "text/html");

                await _userManager.AddToRoleAsync(usuario, "Cliente");
                await NotificarUsuariosAsync(usuario);
            }

            if (!usuario.Activo)
                return Content("<h3>La cuenta está desactivada.</h3>", "text/html");

            var identidadExiste = _context.IdentidadesExternas
                .Any(i => i.Proveedor == "Google" && i.ProveedorId == googleId);

            if (!identidadExiste)
            {
                _context.IdentidadesExternas.Add(new IdentidadExterna
                {
                    UsuarioId = usuario.Id,
                    Proveedor = "Google",
                    ProveedorId = googleId,
                    Email = email
                });
                await _context.SaveChangesAsync();
            }

            var token = await _tokenService.GenerarTokenAsync(usuario);
            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            var html = $@"
<!DOCTYPE html>
<html lang='es'>
<head><meta charset='UTF-8'><title>Autenticación Exitosa</title></head>
<body style='font-family: sans-serif; padding: 2rem;'>
  <h2>Inicio de sesión con Google exitoso</h2>
  <p>Token JWT generado:</p>
  <textarea rows='6' cols='80' readonly>{token}</textarea>
</body>
</html>";
            return Content(html, "text/html");
        }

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
                // No bloquear el flujo si Usuarios.Api no responde
            }
        }
    }
}
