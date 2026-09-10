using ERP.Domain.Model;
using ERP.Domain.Model.Auditing;
using ERP.Domain.Model.Auth;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Security.Claims;
using System.Text.Json;





namespace ERP.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<UsuarioModel>
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor httpContextAccessor)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }


        public DbSet<FuncionarioModel> Funcionarios { get; set; }
        public DbSet<PermissaoModel> Permissoes { get; set; }


        // Estrutura multiloja/empresa
        public DbSet<EmpresaModel> Empresas { get; set; }
        public DbSet<LojaModel> Lojas { get; set; }
        public DbSet<FuncionarioLojaModel> FuncionarioLojas { get; set; }
        public DbSet<FuncionarioLojaClaimModel> FuncionarioLojaClaims { get; set; }

        // Estrutura de segurança de autenticação (sessão, refresh token, tentativas de login e log de eventos de segurança).
        public DbSet<SessaoModel> Sessoes { get; set; }
        public DbSet<RefreshTokenModel> RefreshTokens { get; set; }
        public DbSet<TentativaLoginModel> TentativasLogin { get; set; }
        public DbSet<EventoSegurancaModel> EventosSeguranca { get; set; }

        public DbSet<AuditoriaModel> Auditoria { get; set; }


        // Tabelas do Identity
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UsuarioModel>().ToTable("IUsuarios");

            modelBuilder.Entity<IdentityRole>().ToTable("IPerfis");

            modelBuilder.Entity<IdentityUserRole<string>>().ToTable("IUsuarioPerfis");

            modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("IUsuarioClaims");

            modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("IUsuarioLogins");

            modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("IPerfilClaims");

            modelBuilder.Entity<IdentityUserToken<string>>().ToTable("IUsuarioTokens");

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }


        // AUDITORIA
        private static readonly HashSet<string> CamposIgnoradosNaAuditoria = new()
        {
            "Id",
            "PasswordHash",
            "SecurityStamp",
            "ConcurrencyStamp",
            "NormalizedEmail",
            "NormalizedUserName"
        };

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Detecta as alterações que serão auditadas.
            var dadosAuditoria = PrepararAuditorias();

            // Primeiro salva as alterações normais no banco.
            var resultado = await base.SaveChangesAsync(cancellationToken);

            var auditorias = CriarAuditoriasDepoisDoSave(dadosAuditoria);

            // Se existir alguma auditoria para salvar...
            if (auditorias.Count > 0)
            {
                Auditoria.AddRange(auditorias);

                // Salva somente as auditorias.
                await base.SaveChangesAsync(cancellationToken);
            }

            return resultado;
        }

        private class DadosAuditoria
        {
            // Referência para a entidade que foi alterada.
            public EntityEntry Entry { get; set; } = null!;

            // Ação realizada.
            public TipoAcaoAuditoria Acao { get; set; }

            // Dados anteriores (já prontos para Alteração/Exclusão).
            public string? DadosAnteriores { get; set; }

            public string? DadosNovos { get; set; }
        }

        private List<DadosAuditoria> PrepararAuditorias()
        {
            var auditorias = new List<DadosAuditoria>();

            foreach (var entry in ChangeTracker.Entries())
            {
                // Só auditamos entidades que implementam IAuditable.
                if (entry.Entity is not IAuditable)
                    continue;

                // Ignora entidades que não sofreram alteração.
                if (entry.State != EntityState.Added &&
                    entry.State != EntityState.Modified &&
                    entry.State != EntityState.Deleted)
                {
                    continue;
                }

                // Descobre qual ação aconteceu.
                var acao = entry.State switch
                {
                    EntityState.Added => TipoAcaoAuditoria.Criacao,

                    EntityState.Modified => TipoAcaoAuditoria.Alteracao,

                    EntityState.Deleted => TipoAcaoAuditoria.Exclusao,

                    _ => throw new InvalidOperationException(
                        "Estado da entidade não é válido para auditoria.")
                };

                string? dadosAnteriores = null;
                string? dadosNovos = null;

                // ALTERAÇÃO
                if (entry.State == EntityState.Modified)
                {
                    dadosAnteriores = ObterValoresAlteradosAnteriores(entry);
                    dadosNovos = ObterValoresAlteradosNovos(entry);
                }

                // EXCLUSÃO
                if (entry.State == EntityState.Deleted)
                {
                    dadosAnteriores = ObterValoresAtuais(entry);
                }

                // CRIAÇÃO:
                auditorias.Add(new DadosAuditoria
                {
                    Entry = entry,
                    Acao = acao,
                    DadosAnteriores = dadosAnteriores,
                    DadosNovos = dadosNovos
                });
            }

            return auditorias;
        }

        private List<AuditoriaModel> CriarAuditoriasDepoisDoSave(List<DadosAuditoria> dadosAuditoria)
        {
            var auditorias = new List<AuditoriaModel>();

            // Usuário autenticado.
            var usuario = _httpContextAccessor.HttpContext?.User;

            // UsuarioId vem do Identity/JWT.
            var usuarioId = usuario?.FindFirst("sub")?.Value;

            // Contexto da sessão.
            var funcionarioId = ObterLongClaim(usuario, "funcionarioId");
            var empresaId = ObterLongClaim(usuario, "empresaId");
            var lojaId = ObterLongClaim(usuario, "lojaId");

            // JTI identifica o token/sessão que realizou a operação.
            var jti = usuario?.FindFirst("jti")?.Value;

            // Informações HTTP.
            var httpContext = _httpContextAccessor.HttpContext;

            foreach (var item in dadosAuditoria)
            {
                var registroId = ObterIdRegistro(item.Entry);
                var dadosNovos = item.DadosNovos;
                if (item.Acao == TipoAcaoAuditoria.Criacao)
                {
                    dadosNovos = ObterValoresAtuais(item.Entry);
                }

                var entidade = item.Entry.Metadata.ClrType.Name;

                auditorias.Add(new AuditoriaModel
                {
                    UsuarioId = usuarioId,

                    FuncionarioId = funcionarioId,

                    EmpresaId = empresaId,

                    LojaId = lojaId,

                    Acao = item.Acao,

                    Entidade = entidade,

                    RegistroId = registroId,

                    DataHora = DateTime.UtcNow,

                    Ip = httpContext?
                        .Connection
                        .RemoteIpAddress?
                        .ToString(),

                    UserAgent = httpContext?
                        .Request
                        .Headers["User-Agent"]
                        .ToString(),

                    Jti = jti,

                    DadosAnteriores = item.DadosAnteriores,

                    DadosNovos = dadosNovos
                });
            }

            return auditorias;
        }


        private string ObterIdRegistro(EntityEntry entry)
        {
            // Procura a chave primária definida no EF Core.
            var primaryKey = entry.Metadata.FindPrimaryKey();

            if (primaryKey == null)
            {
                throw new InvalidOperationException(
                    $"A entidade {entry.Metadata.ClrType.Name} não possui chave primária.");
            }

            var property = primaryKey.Properties.First();

            var value = entry.Property(property.Name).CurrentValue;

            value ??= entry.Property(property.Name).OriginalValue;

            return value?.ToString()
                ?? throw new InvalidOperationException(
                    "Não foi possível obter o ID do registro.");
        }


        private string ObterValoresAtuais(EntityEntry entry)
        {
            var valores = new Dictionary<string, object?>();

            foreach (var property in entry.Properties)
            {

                if (CamposIgnoradosNaAuditoria.Contains(property.Metadata.Name))
                    continue;

                valores[property.Metadata.Name] =
                    property.CurrentValue;
            }

            return JsonSerializer.Serialize(valores);
        }

        private string ObterValoresAlteradosAnteriores(EntityEntry entry)
        {
            var valores = new Dictionary<string, object?>();

            foreach (var property in entry.Properties)
            {
                // Só entra se o valor realmente tiver mudado.
                if (!property.IsModified)
                    continue;

                if (CamposIgnoradosNaAuditoria.Contains(property.Metadata.Name))
                    continue;

                valores[property.Metadata.Name] =
                    property.OriginalValue;
            }

            return JsonSerializer.Serialize(valores);
        }
        private string ObterValoresAlteradosNovos(EntityEntry entry)
        {
            var valores = new Dictionary<string, object?>();

            foreach (var property in entry.Properties)
            {
                // Só entra se o valor realmente tiver mudado.
                if (!property.IsModified)
                    continue;

                if (CamposIgnoradosNaAuditoria.Contains(property.Metadata.Name))
                    continue;

                valores[property.Metadata.Name] =
                    property.CurrentValue;
            }

            return JsonSerializer.Serialize(valores);
        }
        private long? ObterLongClaim(ClaimsPrincipal? usuario, string nomeClaim)
        {

            if (usuario == null)
                return null;

            // Procura o valor da claim.
            var valor = usuario
                .FindFirst(nomeClaim)?
                .Value;

            if (string.IsNullOrWhiteSpace(valor))
                return null;

            // Tenta converter o valor da claim para long.
            if (long.TryParse(valor, out var resultado))
                return resultado;
            return null;
        }
    }

}