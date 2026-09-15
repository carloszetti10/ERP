using System.Security.Cryptography;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using ERP.Infrastructure.Data.Seed;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using OS.Infrastructure.Data.Seed;

// Sem framework adicional. Identity real verifica hashing/politica; o modo padrao usa
// store controlado, e --postgres-dev usa somente localhost/erp_dev com rollback final.
var postgres = args.Contains("--postgres-dev");
var services = new ServiceCollection();
services.AddLogging(b => b.ClearProviders());
services.AddHttpContextAccessor();
services.AddIdentityCore<UsuarioModel>(o =>
{
    o.Password.RequireDigit = true; o.Password.RequireLowercase = true;
    o.Password.RequireUppercase = true; o.Password.RequireNonAlphanumeric = false;
    o.Password.RequiredLength = 6; o.User.RequireUniqueEmail = true;
}).AddRoles<IdentityRole>();
if (postgres)
{
    // Validacao ocorre antes de abrir qualquer conexao; nunca imprimir a connection string.
    var raw = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
    if (string.IsNullOrWhiteSpace(raw)) throw new InvalidOperationException("Configure a conexao DEV na sessao local.");
    var cs = new NpgsqlConnectionStringBuilder(raw);
    if (cs.Host is not ("localhost" or "127.0.0.1" or "::1") || cs.Database != "erp_dev")
        throw new InvalidOperationException("Permitido somente PostgreSQL localhost/erp_dev.");
    services.AddDbContext<AppDbContext>(o => o.UseNpgsql(raw));
    services.AddIdentityCore<UsuarioModel>().AddEntityFrameworkStores<AppDbContext>();
    services.AddScoped<IRoleStore<IdentityRole>, Microsoft.AspNetCore.Identity.EntityFrameworkCore.RoleStore<IdentityRole, AppDbContext>>();
}
else
{
    services.AddSingleton<IUserStore<UsuarioModel>, MemoryUsers>();
    services.AddSingleton<IRoleStore<IdentityRole>, MemoryRoles>();
}
using var provider = services.BuildServiceProvider(); // Somente composition root do executavel de testes.
using var scope = provider.CreateScope();
var users = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioModel>>();
var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
var log = new SafeLog();
var dev = new CheckEnvironment { EnvironmentName = Environments.Development };
var prod = new CheckEnvironment { EnvironmentName = Environments.Production };
var count = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception("FAIL " + name); count++; Console.WriteLine("PASS " + name); }
AppDbContext? db = postgres ? scope.ServiceProvider.GetRequiredService<AppDbContext>() : null;
await using var transaction = db is null ? null : await db.Database.BeginTransactionAsync();
var suffix = Guid.NewGuid().ToString("N");
var password = "Aa1!" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
var options = new DevSeedOptions { AdminUser = "seedcheck_" + suffix, AdminEmail = suffix + "@example.invalid", AdminPassword = password };
try
{
    await AdminUserSeed.SeedAdminAsync(users, options, dev, log);
    var admin = await users.FindByNameAsync(options.AdminUser);
    Check(admin is not null && await users.CheckPasswordAsync(admin, password), "DEV cria usuario com senha externa validada pelo Identity");
    var hash = admin!.PasswordHash; var stamp = admin.SecurityStamp;
    options.AdminPassword = "Bb2!" + Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    await AdminUserSeed.SeedAdminAsync(users, options, dev, log);
    if (db is not null) db.ChangeTracker.Clear();
    admin = await users.FindByNameAsync(options.AdminUser);
    Check(admin!.PasswordHash == hash && admin.SecurityStamp == stamp, "segundo seed preserva hash e SecurityStamp");
    Check(await users.CheckPasswordAsync(admin, password) && !await users.CheckPasswordAsync(admin, options.AdminPassword), "senha anterior continua valida; configuracao nova nao redefine senha");
    options.AdminPassword = null;
    await AdminUserSeed.SeedAdminAsync(users, options, dev, log);
    Check((await users.FindByNameAsync(options.AdminUser))!.PasswordHash == hash, "usuario existente preservado mesmo sem credencial configurada");
    var missing = new DevSeedOptions { AdminUser = "missing_" + suffix, AdminEmail = suffix + "missing@example.invalid" };
    await AdminUserSeed.SeedAdminAsync(users, missing, dev, log);
    Check(await users.FindByNameAsync(missing.AdminUser) is null, "senha ausente nao cria usuario nem senha automatica");
    var production = new DevSeedOptions { AdminUser = "prod_" + suffix, AdminEmail = suffix + "prod@example.invalid", AdminPassword = password, DemoPassword = password };
    await AdminUserSeed.SeedAdminAsync(users, production, prod, log);
    Check(await users.FindByNameAsync(production.AdminUser) is null, "Production nao cria administrador DEV");
    // null deliberado: as guardas devem sair antes de tentar resolver ou usar o banco.
    await EmpresaLojaSeed.SeedAsync(null!, users, production, prod, log);
    await EmpresaLojaSeed.SeedAsync(null!, users, new DevSeedOptions(), dev, log);
    Check(true, "demo ignorada em Production e sem senha em DEV antes de acessar banco");
    await DatabaseInitialization.InitializeAsync(null!, prod, new ConfigurationBuilder().Build(), log);
    Check(true, "startup Production padrao nao resolve banco nem executa migrations/seeds");
    var weak = new DevSeedOptions { AdminUser = "weak_" + suffix, AdminEmail = suffix + "weak@example.invalid", AdminPassword = Guid.NewGuid().ToString("N").ToLowerInvariant() };
    var rejected = false;
    try { await AdminUserSeed.SeedAdminAsync(users, weak, dev, log); } catch (InvalidOperationException) { rejected = true; }
    Check(rejected && await users.FindByNameAsync(weak.AdminUser) is null, "politica real do Identity rejeita senha sem maiuscula");
    await RoleSeed.SeedRolesAsync(roles, log);
    var roleId = (await roles.FindByNameAsync("Administrador"))!.Id;
    await RoleSeed.SeedRolesAsync(roles, log);
    Check((await roles.FindByNameAsync("Administrador"))!.Id == roleId && await roles.RoleExistsAsync("Vendedor"), "roles estruturais presentes sem recriacao");
    if (db is not null)
    {
        async Task<string> Snapshot() => string.Join(",", await db.Empresas.CountAsync(), await db.Lojas.CountAsync(), await db.Users.CountAsync(), await db.Funcionarios.CountAsync(), await db.FuncionarioLojas.CountAsync(), await db.FuncionarioLojaClaims.CountAsync(), await db.Permissoes.CountAsync());
        await PermissaoSeed.SeedPermissoesAsync(db, log);
        options.DemoPassword = password;
        await EmpresaLojaSeed.SeedAsync(db, users, options, dev, log);
        var first = await Snapshot();
        var originalHashes = await db.Users.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.PasswordHash);
        await PermissaoSeed.SeedPermissoesAsync(db, log);
        await EmpresaLojaSeed.SeedAsync(db, users, options, dev, log);
        db.ChangeTracker.Clear();
        Check(await Snapshot() == first, "PostgreSQL: segunda inicializacao nao duplica usuarios/empresas/lojas/vinculos/permissoes");
        Check((await db.Users.AsNoTracking().ToListAsync()).All(x => originalHashes[x.Id] == x.PasswordHash), "PostgreSQL: hashes de todos os usuarios preservados");
        Check(await db.Permissoes.AnyAsync(), "PostgreSQL: permissoes estruturais disponiveis");
        await EmpresaLojaSeed.SeedAsync(db, users, production, prod, log);
        Check(await Snapshot() == first, "PostgreSQL: chamada Production nao altera dados demonstrativos");
    }
    Check(log.Messages.All(x => !x.Contains(password) && !x.Contains(hash!)), "logs nao contem senha ou hash");
    Console.WriteLine($"{count} verificacoes passaram. Modo: {(postgres ? "PostgreSQL DEV, transacao revertida" : "isolado, sem banco")}.");
}
finally
{
    // Nao persistir usuarios de verificacao nem tocar no schema/migrations.
    if (transaction is not null) await transaction.RollbackAsync();
}

sealed class CheckEnvironment : IHostEnvironment
{
    public string EnvironmentName { get; set; } = "";
    public string ApplicationName { get; set; } = "SeedChecks";
    public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}
sealed class SafeLog : ILogger
{
    public List<string> Messages { get; } = new();
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel level) => true;
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? error, Func<TState, Exception?, string> formatter) => Messages.Add(formatter(state, error));
}
// Stores controlados mantem o comportamento real de validacao e hashing do UserManager.
sealed class MemoryUsers : IUserPasswordStore<UsuarioModel>, IUserEmailStore<UsuarioModel>
{
    private readonly Dictionary<string, UsuarioModel> rows = new();
    public void Dispose() { }
    public Task<IdentityResult> CreateAsync(UsuarioModel u, CancellationToken c) { rows.Add(u.Id,u); return Task.FromResult(IdentityResult.Success); }
    public Task<IdentityResult> UpdateAsync(UsuarioModel u, CancellationToken c) { rows[u.Id]=u; return Task.FromResult(IdentityResult.Success); }
    public Task<IdentityResult> DeleteAsync(UsuarioModel u, CancellationToken c) { rows.Remove(u.Id); return Task.FromResult(IdentityResult.Success); }
    public Task<UsuarioModel?> FindByIdAsync(string id,CancellationToken c) => Task.FromResult(rows.GetValueOrDefault(id));
    public Task<UsuarioModel?> FindByNameAsync(string name,CancellationToken c) => Task.FromResult(rows.Values.FirstOrDefault(u=>u.NormalizedUserName==name));
    public Task<string> GetUserIdAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.Id);
    public Task<string?> GetUserNameAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.UserName);
    public Task SetUserNameAsync(UsuarioModel u,string? v,CancellationToken c) { u.UserName=v;return Task.CompletedTask; }
    public Task<string?> GetNormalizedUserNameAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.NormalizedUserName);
    public Task SetNormalizedUserNameAsync(UsuarioModel u,string? v,CancellationToken c) { u.NormalizedUserName=v;return Task.CompletedTask; }
    public Task SetPasswordHashAsync(UsuarioModel u,string? v,CancellationToken c) { u.PasswordHash=v;return Task.CompletedTask; }
    public Task<string?> GetPasswordHashAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.PasswordHash);
    public Task<bool> HasPasswordAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.PasswordHash is not null);
    public Task SetEmailAsync(UsuarioModel u,string? v,CancellationToken c) { u.Email=v;return Task.CompletedTask; }
    public Task<string?> GetEmailAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.Email);
    public Task<bool> GetEmailConfirmedAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.EmailConfirmed);
    public Task SetEmailConfirmedAsync(UsuarioModel u,bool v,CancellationToken c) { u.EmailConfirmed=v;return Task.CompletedTask; }
    public Task<UsuarioModel?> FindByEmailAsync(string v,CancellationToken c) => Task.FromResult(rows.Values.FirstOrDefault(u=>u.NormalizedEmail==v));
    public Task<string?> GetNormalizedEmailAsync(UsuarioModel u,CancellationToken c) => Task.FromResult(u.NormalizedEmail);
    public Task SetNormalizedEmailAsync(UsuarioModel u,string? v,CancellationToken c) { u.NormalizedEmail=v;return Task.CompletedTask; }
}
sealed class MemoryRoles : IRoleStore<IdentityRole>
{
    private readonly Dictionary<string,IdentityRole> rows=new();
    public void Dispose() { }
    public Task<IdentityResult> CreateAsync(IdentityRole r,CancellationToken c) { rows.Add(r.Id,r);return Task.FromResult(IdentityResult.Success); }
    public Task<IdentityResult> UpdateAsync(IdentityRole r,CancellationToken c) { rows[r.Id]=r;return Task.FromResult(IdentityResult.Success); }
    public Task<IdentityResult> DeleteAsync(IdentityRole r,CancellationToken c) { rows.Remove(r.Id);return Task.FromResult(IdentityResult.Success); }
    public Task<string> GetRoleIdAsync(IdentityRole r,CancellationToken c) => Task.FromResult(r.Id);
    public Task<string?> GetRoleNameAsync(IdentityRole r,CancellationToken c) => Task.FromResult(r.Name);
    public Task SetRoleNameAsync(IdentityRole r,string? v,CancellationToken c) {r.Name=v;return Task.CompletedTask;}
    public Task<string?> GetNormalizedRoleNameAsync(IdentityRole r,CancellationToken c) => Task.FromResult(r.NormalizedName);
    public Task SetNormalizedRoleNameAsync(IdentityRole r,string? v,CancellationToken c) {r.NormalizedName=v;return Task.CompletedTask;}
    public Task<IdentityRole?> FindByIdAsync(string id,CancellationToken c) => Task.FromResult(rows.GetValueOrDefault(id));
    public Task<IdentityRole?> FindByNameAsync(string v,CancellationToken c) => Task.FromResult(rows.Values.FirstOrDefault(r=>r.NormalizedName==v));
}
