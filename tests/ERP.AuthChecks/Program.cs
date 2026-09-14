using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using ERP.Api.Authentication;
using ERP.Application.Auth;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

// Executa o middleware JwtBearer real em loopback, com chave efemera e repositorio controlado.
// Nao inicia Program.cs da API, migrations ou seeds e nao conecta a qualquer banco.
// A consulta EF e os endpoints de negocio sao cobertos separadamente pelo roteiro DEV real.
var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");
var store = new SessionStore();
builder.Services.AddSingleton(store);
builder.Services.AddScoped<ISessaoRepository, CheckSessionRepository>();
var secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
var jwtOptions = new JwtOptions
{
    Issuer = "session-checks", Audience = "access-checks",
    AudienceSelecaoLoja = "selection-checks", SigningKey = secret
};
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = jwtOptions.Issuer,
        ValidateAudience = true, ValidAudience = jwtOptions.Audience,
        ValidateLifetime = true, ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secret)),
        ClockSkew = TimeSpan.Zero
    };
    options.Events = new JwtBearerEvents { OnTokenValidated = SessionTokenValidation.ValidateAsync };
});
builder.Services.AddAuthorization();
await using var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/protected", () => Results.Ok()).RequireAuthorization();

// Simula somente a fronteira HTTP anonima da selecao, usando o service de token real.
// Audience de selecao nao passa pelo OnTokenValidated oficial e nao precisa de sid.
var selectionService = new JwtSelecaoLojaTokenService(Options.Create(jwtOptions), Options.Create(new AuthOptions()));
app.MapPost("/selection", (HttpContext context) =>
{
    var header = context.Request.Headers.Authorization.ToString();
    return header.StartsWith("Bearer ") && selectionService.ValidarToken(header[7..]) is not null
        ? Results.Ok() : Results.Unauthorized();
});
await app.StartAsync();
var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
using var client = new HttpClient { BaseAddress = new Uri(address) };
var passed = 0;
var user = Guid.NewGuid().ToString();
var now = DateTime.UtcNow;
var active = AddSession(user, now.AddHours(1));

Guid AddSession(string owner, DateTime expiration, DateTime? revoked = null)
{
    var id = Guid.NewGuid();
    store.Sessions[id] = new SessaoModel { Id = id, UsuarioId = owner, ExpiraEm = expiration, RevogadoEm = revoked };
    return id;
}

string Token(string? sub, string? sid, DateTime? expiration = null, bool wrongKey = false)
{
    var claims = new List<Claim>();
    if (sub is not null) claims.Add(new Claim("sub", sub));
    if (sid is not null) claims.Add(new Claim("sid", sid));
    var key = wrongKey ? RandomNumberGenerator.GetBytes(48) : System.Text.Encoding.UTF8.GetBytes(secret);
    return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        jwtOptions.Issuer, jwtOptions.Audience, claims,
        expires: expiration ?? DateTime.UtcNow.AddMinutes(15),
        signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)));
}

async Task Check(string name, string token, HttpStatusCode expected, int expectedQueries = 1,
    string path = "/protected", HttpMethod? method = null)
{
    var previous = store.Calls;
    using var request = new HttpRequestMessage(method ?? HttpMethod.Get, path);
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    using var response = await client.SendAsync(request);
    if (response.StatusCode != expected || store.Calls - previous != expectedQueries)
        throw new InvalidOperationException($"FAIL {name}: HTTP {(int)response.StatusCode}, queries {store.Calls - previous}");
    // Somente nome do cenario e status; nunca registrar JWT, cabecalhos ou segredos.
    Console.WriteLine($"PASS {name}: HTTP {(int)response.StatusCode}");
    passed++;
}

await Check("active session", Token(user, active.ToString()), HttpStatusCode.OK);
await Check("missing sub", Token(null, active.ToString()), HttpStatusCode.Unauthorized, 0);
await Check("blank sub", Token(" ", active.ToString()), HttpStatusCode.Unauthorized, 0);
await Check("missing sid", Token(user, null), HttpStatusCode.Unauthorized, 0);
await Check("invalid sid", Token(user, "not-a-guid"), HttpStatusCode.Unauthorized, 0);
await Check("unknown sid", Token(user, Guid.NewGuid().ToString()), HttpStatusCode.Unauthorized);
await Check("empty Guid sid", Token(user, Guid.Empty.ToString()), HttpStatusCode.Unauthorized);
await Check("other user session", Token(Guid.NewGuid().ToString(), active.ToString()), HttpStatusCode.Unauthorized);
var revoked = AddSession(user, now.AddHours(1), now);
await Check("revoked session", Token(user, revoked.ToString()), HttpStatusCode.Unauthorized);
var expired = AddSession(user, now.AddSeconds(-1));
await Check("absolute session expiry", Token(user, expired.ToString()), HttpStatusCode.Unauthorized);
await Check("expired JWT", Token(user, active.ToString(), now.AddMinutes(-10)), HttpStatusCode.Unauthorized, 0);
await Check("invalid signature", Token(user, active.ToString(), wrongKey: true), HttpStatusCode.Unauthorized, 0);

// O mesmo JWT e reutilizado para mostrar que a decisao muda sem esperar sua expiracao.
var tokenA = Token(user, active.ToString());
store.Sessions[active].RevogadoEm = DateTime.UtcNow;
await Check("same JWT immediately after revocation", tokenA, HttpStatusCode.Unauthorized);
var other = AddSession(user, now.AddHours(1));
await Check("unrevoked session remains valid", Token(user, other.ToString()), HttpStatusCode.OK);
store.Sessions.Remove(other);
await Check("removed session", Token(user, other.ToString()), HttpStatusCode.Unauthorized);

var selectionToken = selectionService.GerarToken(user, 1, 1);
await Check("selection token rejected as access token", selectionToken, HttpStatusCode.Unauthorized, 0);
await Check("selection token without sid still valid for selection", selectionToken, HttpStatusCode.OK, 0,
    "/selection", HttpMethod.Post);
Console.WriteLine($"{passed} checks passed. No database accessed.");
await app.StopAsync();

sealed class SessionStore
{
    public Dictionary<Guid, SessaoModel> Sessions { get; } = new();
    public int Calls { get; set; }
}

// O double so implementa a consulta leve; qualquer uso acidental de BuscarPorId/Include falha.
// Estado compartilhado entre escopos representa revogacoes observaveis na proxima request.
sealed class CheckSessionRepository(SessionStore store) : ISessaoRepository
{
    public Task<bool> EstaAtivaAsync(Guid id, string user, DateTime now, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        store.Calls++;
        return Task.FromResult(store.Sessions.TryGetValue(id, out var session)
            && session.UsuarioId == user && session.EstaValida(now));
    }
    public Task<SessaoModel> Criar(SessaoModel session) => throw new NotSupportedException();
    public Task<SessaoModel?> BuscarPorId(Guid id) => throw new NotSupportedException();
    public Task<List<SessaoModel>> ListarAtivasDoUsuario(string user, DateTime now) => throw new NotSupportedException();
    public Task AtualizarUltimoUso(Guid id, DateTime now) => throw new NotSupportedException();
    public Task AtualizarLojaAtual(Guid id, long storeId) => throw new NotSupportedException();
    public Task Revogar(Guid id, string reason) => throw new NotSupportedException();
    public Task RevogarTodasDoUsuario(string user, string reason, Guid? exceto = null) => throw new NotSupportedException();
}
