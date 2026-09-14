using System.Security.Claims;

namespace ERP.Application.ZHelpers.UsuarioLogado
{
    public interface IUsuarioLogado
    {
        bool Autenticado { get; }
        string? IdUsuario { get; }
        string? UserName { get; }
        string? Email { get; }
        long? IdFuncionario { get; }
        long? IdEmpresa { get; }
        long? IdLoja { get; }
        Guid? IdSessao { get; }

        string retornarUserLogado();
        Task<long> RetornarIdFuncionarioLogado();

        IEnumerable<Claim> Claims { get; }

        Task<bool> VerificarSeTemPermissao(string codPermissao);
        bool EhAdministrador();
        public void RetornarExecaoSeNaoLogado();
    }
}
