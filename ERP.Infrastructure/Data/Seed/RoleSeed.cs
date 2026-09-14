using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Data.Seed
{
    public static class RoleSeed
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
        {
            // Seed estrutural: nomes estaveis, sem credenciais, criados somente quando ausentes.
            string[] roles =
            {
                "Administrador",
                "Vendedor"
               
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!result.Succeeded) throw new InvalidOperationException("Seed estrutural de roles falhou.");
                    logger.LogInformation("Seed estrutural: role criada.");
                }
                else logger.LogInformation("Seed estrutural: role ja existente.");
            }
        }
    }
}
