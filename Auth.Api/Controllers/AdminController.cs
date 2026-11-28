using Auth.Api.DTOs;
using Auth.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auth.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Administrador")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET api/admin/usuarios
        [HttpGet("usuarios")]
        public async Task<IActionResult> ListarUsuarios()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            var lista = new List<UsuarioAdminDto>();

            foreach (var u in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(u);
                lista.Add(new UsuarioAdminDto
                {
                    Id = u.Id,
                    Email = u.Email ?? string.Empty,
                    Nombres = u.Nombres,
                    Apellidos = u.Apellidos,
                    Activo = u.Activo,
                    Roles = roles.ToList()
                });
            }

            return Ok(lista);
        }

        // PUT api/admin/asignar-rol
        [HttpPut("asignar-rol")]
        public async Task<IActionResult> AsignarRol([FromBody] AsignarRolDto dto)
        {
            var usuario = await _userManager.FindByIdAsync(dto.UsuarioId);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            if (!await _roleManager.RoleExistsAsync(dto.Rol))
                return BadRequest(new { mensaje = "El rol especificado no existe." });

            var rolesActuales = await _userManager.GetRolesAsync(usuario);

            // Proteger al último administrador activo
            if (rolesActuales.Contains("Administrador") && dto.Rol != "Administrador")
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var otrosAdminsActivos = admins.Count(a => a.Id != usuario.Id && a.Activo);
                if (otrosAdminsActivos == 0)
                    return BadRequest(new { mensaje = "No se puede quitar el rol al último administrador activo." });
            }

            await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
            await _userManager.AddToRoleAsync(usuario, dto.Rol);

            return Ok(new { mensaje = $"Rol '{dto.Rol}' asignado correctamente." });
        }

        // PUT api/admin/cambiar-estado
        [HttpPut("cambiar-estado")]
        public async Task<IActionResult> CambiarEstado([FromBody] CambiarEstadoDto dto)
        {
            var usuario = await _userManager.FindByIdAsync(dto.UsuarioId);
            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            // Evitar desactivar al último administrador activo
            if (!dto.Activo && await _userManager.IsInRoleAsync(usuario, "Administrador"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Administrador");
                var otrosAdminsActivos = admins.Count(a => a.Id != usuario.Id && a.Activo);
                if (otrosAdminsActivos == 0)
                    return BadRequest(new { mensaje = "No se puede desactivar al último administrador activo." });
            }

            usuario.Activo = dto.Activo;
            await _userManager.UpdateAsync(usuario);

            var estadoTexto = dto.Activo ? "activado" : "desactivado";
            return Ok(new { mensaje = $"Usuario {estadoTexto} correctamente." });
        }
    }
}
