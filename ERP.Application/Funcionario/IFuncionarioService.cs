

using ERP.Application.ZDTOS.Funcionario;
using ERP.Application.ZDTOS.Funcionario.Filtro;

namespace ERP.Application.Funcionario
{
    public interface IFuncionarioService
    {
        Task<FuncionarioDto> Criar(CriarFuncionarioDto dto);
        Task<FuncionarioDto?> BuscarPorId(long id);
        Task<List<FuncionarioDto>> ListarFuncionarioEmpresa();
        Task<FuncionarioDto> Atualizar(long id, AtualizarFuncionarioDto dto);
        Task Remover(long id);
        Task<ResultadoPaginadoFuncionarioDto> ListarPaginado(FiltroFuncionarioDto filtro);
    }
}
