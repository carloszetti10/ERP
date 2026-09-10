using ERP.Domain.Model.Auth;

namespace ERP.Application.Auth
{
    public interface ISessaoRepository
    {
        Task<SessaoModel> Criar(SessaoModel sessao);
        Task<SessaoModel?> BuscarPorId(Guid id);
        Task<List<SessaoModel>> ListarAtivasDoUsuario(string usuarioId, DateTime agoraUtc);
        Task AtualizarUltimoUso(Guid sessaoId, DateTime agoraUtc);
        Task AtualizarLojaAtual(Guid sessaoId, long lojaId);
        Task Revogar(Guid sessaoId, string motivo);
        Task RevogarTodasDoUsuario(string usuarioId, string motivo, Guid? exceto = null);
    }
}
