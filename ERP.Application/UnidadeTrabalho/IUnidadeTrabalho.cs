
namespace ERP.Application.UnidadeTrabalho
{
    public interface IUnidadeTrabalho
    {
        Task IniciarTransacaoAsync();
        Task ConfirmarTransacaoAsync();
        Task DesfazerTransacaoAsync();
        Task<int> SalvarAlteracoesAsync();
    }
}
