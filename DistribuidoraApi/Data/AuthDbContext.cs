using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DistribuidoraApi.Data
{
    // Contexto de usuarios y roles (ASP.NET Core Identity)
    public class AuthDbContext : IdentityDbContext
    {
        // Ids fijos de los roles: así la migración no cambia cada vez
        public const string RolAdminId = "a1b2c3d4-0001-4000-8000-000000000001";
        public const string RolComercialId = "a1b2c3d4-0002-4000-8000-000000000002";
        public const string RolAlmacenId = "a1b2c3d4-0003-4000-8000-000000000003";
        public const string RolLectorId = "a1b2c3d4-0004-4000-8000-000000000004";

        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Imprescindible: crea las tablas de Identity (AspNetUsers, AspNetRoles...)
            base.OnModelCreating(builder);

            // Roles iniciales
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole { Id = RolAdminId, Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = RolAdminId },
                new IdentityRole { Id = RolComercialId, Name = "Comercial", NormalizedName = "COMERCIAL", ConcurrencyStamp = RolComercialId },
                new IdentityRole { Id = RolAlmacenId, Name = "Almacen", NormalizedName = "ALMACEN", ConcurrencyStamp = RolAlmacenId },
                new IdentityRole { Id = RolLectorId, Name = "Lector", NormalizedName = "LECTOR", ConcurrencyStamp = RolLectorId }
            );
        }
    }
}