using ERP.Domain.Model.Auth;

namespace ERP.Application.Auth
{
    public interface ISessaoRepository
    {
        Task<SessaoModel> Criar(SessaoModel sessao);
        Task<SessaoModel?> BuscarPorId(Guid id);

        // Consulta de autenticacao: verifica a sessao sem materializar a entidade ou seus refresh tokens.
        Task<bool> EstaAtivaAsync(Guid sessaoId, string usuarioId, DateTime agoraUtc,
            CancellationToken cancellationToken = default);
        Task<List<SessaoModel>> ListarAtivasDoUsuario(string usuarioId, DateTime agoraUtc);
        Task AtualizarUltimoUso(Guid sessaoId, DateTime agoraUtc);
        Task AtualizarLojaAtual(Guid sessaoId, long lojaId);
        Task Revogar(Guid sessaoId, string motivo);
        Task RevogarTodasDoUsuario(string usuarioId, string motivo, Guid? exceto = null);
    }
}
