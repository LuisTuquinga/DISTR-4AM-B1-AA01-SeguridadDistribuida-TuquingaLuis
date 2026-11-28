using Auth.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Api.Data
{
    public class AuthDbContext : IdentityDbContext<ApplicationUser>
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        public DbSet<IdentidadExterna> IdentidadesExternas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<IdentidadExterna>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => new { x.Proveedor, x.ProveedorId }).IsUnique();
            });
        }
    }
}
