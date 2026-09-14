
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ERP.Domain.Excecoes;
using Microsoft.AspNetCore.Http;



namespace ERP.Application.ZHelpers.UsuarioLogado
{

    public class UsuarioLogado : IUsuarioLogado
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UsuarioLogado(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? Usuario => _httpContextAccessor.HttpContext?.User;

        public bool Autenticado => Usuario?.Identity?.IsAuthenticated ?? false;

        public bool EhAdministrador()
        {
            return Usuario?.IsInRole("Administrador") ?? false;
        }

        public string? IdUsuario => Usuario?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value ?? Usuario?.FindFirst("sub")?.Value;

        public string? UserName =>
            Usuario?.FindFirst(JwtRegisteredClaimNames.Name)?.Value ?? Usuario?.FindFirst("name")?.Value;

        public string? Email => Usuario?.FindFirst(ClaimTypes.Email)?.Value ?? Usuario?.FindFirst(JwtRegisteredClaimNames.Email)?.Value;

        public long? IdFuncionario => LerClaimLong("funcionarioId");
        public long? IdEmpresa => LerClaimLong("empresaId");
        public long? IdLoja => LerClaimLong("lojaId");
        public Guid? IdSessao => LerClaimGuid("sid");

        public IEnumerable<Claim> Claims => Usuario?.Claims ?? Enumerable.Empty<Claim>();

        public string retornarUserLogado()
        {
            if (!Autenticado)
                throw new UnauthorizedAccessException();

            return IdUsuario!;
        }

        public Task<long> RetornarIdFuncionarioLogado()
        {
            if (!Autenticado)
                throw new UnauthorizedAccessException();

            if (IdFuncionario is null)
                throw new EntidadeNaoEncontradaException("O usuário logado não possui um funcionário vinculado.");

            return Task.FromResult(IdFuncionario.Value);
        }

        public Task<bool> VerificarSeTemPermissao(string codPermissao)
        {
            var temPermissao = Usuario?.Claims.Any(c => c.Type == "Permissao" && c.Value == codPermissao) ?? false;
            return Task.FromResult(temPermissao);
        }

        private Guid? LerClaimGuid(string tipoClaim)
        {
            var valor = Usuario?.FindFirst(tipoClaim)?.Value;
            return Guid.TryParse(valor, out var id) ? id : null;
        }

        private long? LerClaimLong(string tipoClaim)
        {
            var valor = Usuario?.FindFirst(tipoClaim)?.Value;
            return long.TryParse(valor, out var id) ? id : null;
        }




        public void RetornarExecaoSeNaoLogado()
        {
            if (!Autenticado)
            {
                throw new UnauthorizedAccessException("Usuário não autenticado.");
            }
        }
    }
}
