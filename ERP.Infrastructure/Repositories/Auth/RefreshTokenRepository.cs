using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.Auth;
using ERP.Domain.Model.Auth;

namespace ERP.Infrastructure.Repositories.Auth
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;
        public RefreshTokenRepository(AppDbContext context) => _context = context;

        public async Task<RefreshTokenModel> Criar(RefreshTokenModel token)
        {
            await _context.RefreshTokens.AddAsync(token);
            await _context.SaveChangesAsync();
            return token;
        }

        public async Task<RefreshTokenModel?> BuscarPorHash(string tokenHash) =>
            await _context.RefreshTokens
                .Include(t => t.Sessao)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

        public async Task Rotacionar(Guid tokenAntigoId, Guid tokenNovoId, DateTime agoraUtc)
        {
            await _context.RefreshTokens
                .Where(t => t.Id == tokenAntigoId)
                .ExecuteUpdateAsync(t => t
                    .SetProperty(x => x.UsadoEm, agoraUtc)
                    .SetProperty(x => x.SubstituidoPorId, tokenNovoId)
                    .SetProperty(x => x.MotivoRevogacao, "Rotacionado"));
        }

        public async Task RevogarFamilia(Guid familyId, string motivo)
        {
            var agora = DateTime.UtcNow;
            await _context.RefreshTokens
                .Where(t => t.FamilyId == familyId && t.RevogadoEm == null)
                .ExecuteUpdateAsync(t => t
                    .SetProperty(x => x.RevogadoEm, agora)
                    .SetProperty(x => x.MotivoRevogacao, motivo));
        }
    }
}
