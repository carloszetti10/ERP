using ERP.Application.Auth;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace ERP.Infrastructure.Repositories.Auth
{
    public class SessaoRepository : ISessaoRepository
    {
        private readonly AppDbContext _context;
        public SessaoRepository(AppDbContext context) => _context = context;

        public async Task<SessaoModel> Criar(SessaoModel sessao)
        {
            await _context.Sessoes.AddAsync(sessao);
            await _context.SaveChangesAsync();
            return sessao;
        }

        public async Task<SessaoModel?> BuscarPorId(Guid id) =>
            await _context.Sessoes
                .Include(s => s.RefreshTokens)
                .FirstOrDefaultAsync(s => s.Id == id);

        // A PK Id restringe o EXISTS a uma sessao. Nao usamos BuscarPorId porque seu Include
        // carregaria o historico de refresh tokens em toda request. Sem cache: revogacao deve
        // valer na proxima autenticacao, inclusive para JWTs ainda dentro de sua validade.
        public Task<bool> EstaAtivaAsync(Guid sessaoId, string usuarioId, DateTime agoraUtc,
            CancellationToken cancellationToken = default) =>
            _context.Sessoes.AsNoTracking().AnyAsync(s =>
                s.Id == sessaoId && s.UsuarioId == usuarioId &&
                s.RevogadoEm == null && s.ExpiraEm > agoraUtc, cancellationToken);

        public async Task<List<SessaoModel>> ListarAtivasDoUsuario(string usuarioId, DateTime agoraUtc) =>
            await _context.Sessoes
                .Where(s => s.UsuarioId == usuarioId && s.RevogadoEm == null && s.ExpiraEm > agoraUtc)
                .OrderByDescending(s => s.UltimoUsoEm)
                .ToListAsync();

        public async Task AtualizarUltimoUso(Guid sessaoId, DateTime agoraUtc)
        {
            await _context.Sessoes
                .Where(s => s.Id == sessaoId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.UltimoUsoEm, agoraUtc));
        }

        public async Task AtualizarLojaAtual(Guid sessaoId, long lojaId)
        {
            await _context.Sessoes
                .Where(s => s.Id == sessaoId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.LojaAtualId, lojaId));
        }

        public async Task Revogar(Guid sessaoId, string motivo)
        {
            var agora = DateTime.UtcNow;
            await _context.Sessoes
                .Where(s => s.Id == sessaoId && s.RevogadoEm == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.RevogadoEm, agora)
                    .SetProperty(x => x.MotivoRevogacao, motivo));
        }

        public async Task RevogarTodasDoUsuario(string usuarioId, string motivo, Guid? exceto = null)
        {
            var agora = DateTime.UtcNow;
            var query = _context.Sessoes.Where(s => s.UsuarioId == usuarioId && s.RevogadoEm == null);
            if (exceto is not null)
                query = query.Where(s => s.Id != exceto.Value);

            await query.ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RevogadoEm, agora)
                .SetProperty(x => x.MotivoRevogacao, motivo));
        }
    }
}
