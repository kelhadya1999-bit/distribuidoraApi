using Microsoft.AspNetCore.Identity;

namespace DistribuidoraApi.Data
{
    public static class SeedIdentity
    {
        // Crea el usuario administrador si todavía no existe
        public static async Task CrearAdminInicialAsync(IServiceProvider services, IConfiguration configuration)
        {
            var email = configuration["AdminInicial:Email"];
            var password = configuration["AdminInicial:Password"];

            // Si no está configurado, no se crea (por ejemplo, en producción)
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            using var scope = services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;   // ya existe
            }

            var admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var resultado = await userManager.CreateAsync(admin, password);

            if (resultado.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}