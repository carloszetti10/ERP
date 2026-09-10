using ERP.Application.Auth;
using ERP.Infrastructure.Repositories.Auth;
using ERP.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.DependencyInjection;

public static class AuthDependencyInjection
{
    public static IServiceCollection AddAutenticacaoSeguranca(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AuthOptions>(
            configuration.GetSection(AuthOptions.SecaoConfiguracao));

        services.Configure<JwtOptions>(
            configuration.GetSection(JwtOptions.SecaoConfiguracao));

        services.AddScoped<ISessaoRepository, SessaoRepository>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<ITentativaLoginRepository, TentativaLoginRepository>();

        services.AddScoped<IEventoSegurancaRepository, EventoSegurancaRepository>();

        services.AddScoped<IAccessTokenService, JwtAccessTokenService>();

        services.AddScoped<ISelecaoLojaTokenService, JwtSelecaoLojaTokenService>();

        services.AddScoped<AuthService>();

        return services;
    }
}