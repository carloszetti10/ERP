using ERP.Domain.Model;

namespace ERP.Domain.Interfaces.Repositories
{
    public interface ILojaRepository
    {
        Task<LojaModel> AdicionarLojaAsync(LojaModel loja);

        Task<LojaModel?> ObterLojaPorIdAsync(long id);

        Task<LojaModel?> ObterLojaGeralPorDocumentoAsync(string documento);

        Task AtualizarLojaAsync(LojaModel loja);

        Task RemoverLojaAsync(LojaModel loja);

        Task<bool> ExisteLojaAsync(long id);

        Task<List<LojaModel>> ObterTodasLojasPorEmpresaAsync(long idEmpresa);

    }
}