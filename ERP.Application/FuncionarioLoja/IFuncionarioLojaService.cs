
using ERP.Application.ZDTOS.FuncionarioLoja;
using ERP.Domain.DTOs.FuncionarioLoja;
using ERP.Domain.DTOs.Loja;
using ERP.Domain.Enums;
using ERP.Domain.Model;

namespace ERP.Application.FuncionarioLoja
{
    public interface IFuncionarioLojaService
    {

        Task<FuncionarioLojaModel> CriarVinculoFuncionarioLojaAsync(CriarFuncionarioLojaDto dto);
        Task<List<LojaDto>> ListarLojasAtivasDoFuncionarioLogado();

        Task<FuncionarioLojaDto?> BuscarVinculoAtivoFuncionarioLogado();

        Task<List<string>> BuscarPermissoesFuncionarioSelecionado(long funcionarioLojaId);

        Task SincronizarPermissoesFuncionarioSelecionado(long funcionarioLojaId,List<string> nomesPermissoes);
        Task<List<FuncionarioLojaDto>> ListarVinculos();


        Task<List<LojaDto>> ListarLojasAtivasDoFuncionario(long funcionarioId);

        Task<FuncionarioLojaDto?> BuscarVinculoAtivoDoFuncionario(long funcionarioId, long lojaId, long empresaId);

        Task AdicionarPermissaoPorTipoUsuario(TipoUsuario tipoUsuario, FuncionarioLojaModel idFuncionarioLoja);
        Task SincronizarPermissoes(FuncionarioLojaModel vinculo, List<string> nomesPermissoes);

    }
}