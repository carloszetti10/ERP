using ERP.Domain.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OS.Infrastructure.Data.Seed;

namespace ERP.Infrastructure.Data.Seed;

public static class DatabaseInitialization
{
    public static async Task InitializeAsync(IServiceProvider services, IHostEnvironment environment,
        IConfiguration configuration, ILogger logger)
    {
        var development = environment.IsDevelopment();
        // Fora de DEV o processo web nao migra o banco. Estrutura so e inicializada por
        // opt-in explicito do operador, depois das migrations aplicadas no deploy.
        var structural = development || configuration.GetValue<bool>("DatabaseInitialization:StructuralSeedsEnabled");
        if (!structural)
        {
            logger.LogInformation("Inicializacao de banco ignorada: migrations e seeds automaticos desabilitados fora de Development.");
            return;
        }

        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (development)
        {
            await context.Database.MigrateAsync();
            logger.LogInformation("Migrations de Development verificadas.");
        }

        // Roles e permissoes sao metadados estruturais, sem usuarios ou credenciais.
        await RoleSeed.SeedRolesAsync(scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(), logger);
        await PermissaoSeed.SeedPermissoesAsync(context, logger);
        if (!development)
        {
            logger.LogInformation("Seeds estruturais executados por opt-in; dados DEV ignorados.");
            return;
        }

        var options = configuration.GetSection(DevSeedOptions.SectionName).Get<DevSeedOptions>() ?? new();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioModel>>();
        await AdminUserSeed.SeedAdminAsync(users, options, environment, logger);
        await EmpresaLojaSeed.SeedAsync(context, users, options, environment, logger);
    }
}
