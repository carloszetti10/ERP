

using ERP.Domain.Model;

namespace ERP.Application.Permissao
{
    public interface IPermissaoRepository
    {
        Task<PermissaoModel?> BuscarPorId(long id);

        Task<PermissaoModel?> BuscarPorNome(string nome);

        Task<List<PermissaoModel>> Listar();
    }
}
