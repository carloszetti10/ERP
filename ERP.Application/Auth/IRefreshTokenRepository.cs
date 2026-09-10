using ERP.Domain.Model.Auth;

namespace ERP.Application.Auth
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshTokenModel> Criar(RefreshTokenModel token);

        // Traz o token pelo hash já incluindo a Sessao (pra AuthService não precisar buscar de novo).
        Task<RefreshTokenModel?> BuscarPorHash(string tokenHash);

        // Marca o token atual como usado/substituído e liga ao novo (rotação).
        Task Rotacionar(Guid tokenAntigoId, Guid tokenNovoId, DateTime agoraUtc);

        // Reuso detectado: revoga TODOS os tokens da família (a sessão inteira fica comprometida).
        Task RevogarFamilia(Guid familyId, string motivo);
    }
}
