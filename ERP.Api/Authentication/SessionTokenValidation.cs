using ERP.Application.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace ERP.Api.Authentication;

public static class SessionTokenValidation
{
    public static async Task ValidateAsync(TokenValidatedContext context)
    {
        // O JwtBearer ja verificou assinatura, issuer, audience e lifetime. Com MapInboundClaims
        // false usamos os nomes JWT brutos; assinatura valida nao substitui uma sessao ativa.
        var usuarioId = context.Principal?.FindFirst("sub")?.Value;
        var sid = context.Principal?.FindFirst("sid")?.Value;
        if (string.IsNullOrWhiteSpace(usuarioId) || !Guid.TryParse(sid, out var sessaoId))
        {
            context.Fail("Unauthorized");
            return;
        }

        // RequestServices preserva o escopo do DbContext da request, sem capturar dependencias
        // scoped na configuracao das options. Nao registramos claims, tokens ou detalhes da sessao.
        var sessoes = context.HttpContext.RequestServices.GetRequiredService<ISessaoRepository>();
        if (!await sessoes.EstaAtivaAsync(sessaoId, usuarioId, DateTime.UtcNow,
                context.HttpContext.RequestAborted))
        {
            // Logout, revogacao remota e expiracao absoluta invalidam todos os JWTs do sid
            // na proxima request. A resposta publica continua sendo 401, sem motivo sensivel.
            context.Fail("Unauthorized");
        }
    }
}
