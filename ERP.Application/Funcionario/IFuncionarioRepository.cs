

using ERP.Application.ZDTOS.Funcionario.Filtro;
using ERP.Domain.Model;

namespace ERP.Application.Funcionario
{
    public interface IFuncionarioRepository
    {
        Task<FuncionarioModel> Adicionar(FuncionarioModel tecnico);

        Task<FuncionarioModel?> BuscarPorId(long id, long idEmpresa);

        Task<FuncionarioModel?> BuscarPorUsuarioId(string usuarioId);

        Task<List<FuncionarioModel>> ListarFuncionarioEmpresa(long idEmpresa);

        Task Atualizar(FuncionarioModel tecnico);

        Task Remover(FuncionarioModel tecnico);
        Task<(List<FuncionarioModel> item, int total)> ListarPaginado(FiltroFuncionarioDto filtro, long idEmpresa);
    }
}
