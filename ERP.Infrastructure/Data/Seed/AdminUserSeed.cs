using ERP.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Data.Seed;

public static class AdminUserSeed
{
    public static async Task SeedAdminAsync(UserManager<UsuarioModel> userManager,
        DevSeedOptions options, IHostEnvironment environment, ILogger logger)
    {
        // Administrador de desenvolvimento nao e bootstrap de producao. A guarda tambem
        // protege chamadas diretas ao seed, alem da selecao feita no startup.
        if (!environment.IsDevelopment())
        {
            logger.LogInformation("Seed de administrador DEV ignorado fora de Development.");
            return;
        }

        if (string.IsNullOrWhiteSpace(options.AdminUser))
        {
            logger.LogInformation("Seed de administrador DEV nao executado: credencial nao configurada.");
            return;
        }

        // Idempotencia inclui preservar hash e SecurityStamp. Alterar configuracao de seed
        // nunca deve servir como reset de senha de uma conta que ja existe.
        if (await userManager.FindByNameAsync(options.AdminUser) is not null)
        {
            logger.LogInformation("Administrador DEV ja existente; credenciais preservadas.");
            return;
        }

        if (string.IsNullOrWhiteSpace(options.AdminPassword) || string.IsNullOrWhiteSpace(options.AdminEmail))
        {
            logger.LogInformation("Seed de administrador DEV nao executado: credencial nao configurada.");
            return;
        }

        var user = new UsuarioModel
        {
            UserName = options.AdminUser, Email = options.AdminEmail,
            EmailConfirmed = true, Ativo = true
        };
        // CreateAsync aplica os validadores reais do Identity. Nao expor mensagens de
        // validadores que possam interpolar dados fornecidos na configuracao.
        var result = await userManager.CreateAsync(user, options.AdminPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException("Seed de administrador DEV falhou na validacao do Identity.");

        logger.LogInformation("Seed de administrador DEV executado: usuario criado.");
    }
}
