using ERP.Domain.Enums;
using ERP.Domain.Model;

namespace ERP.Application.FuncionarioLoja
{
    public interface IFuncionarioLojaRepository
    {

        Task<FuncionarioLojaModel> AdicionarVinculoFuncionarioLojaAsync(FuncionarioLojaModel vinculo);
        Task<List<LojaModel>> ListarLojasAtivasDoFuncionario(long funcionarioId);
        Task<FuncionarioLojaModel?> BuscarVinculoAtivo(long funcionarioId, long lojaId, long empresaId);
        Task<List<string>> BuscarPermissoes(long funcionarioLojaId);
        Task<List<FuncionarioLojaModel>> ListarTodosVinculosPorEmpresaAsync(long empresaId);
        Task SincronizarPermissoes(long funcionarioLojaId, List<string> nomesPermissoes);
        Task<FuncionarioLojaModel?> BuscarVinculoPorId(long funcionarioLojaId);
        Task AdicionarPermissaoPorTipoUser(TipoUsuario tipo, FuncionarioLojaModel vinculo);
    }
}
