using ERP.Domain.Model;
using System.Security.Claims;


namespace ERP.Application.Auth
{
    public interface IAccessTokenService
    {
 
        string GerarToken(UsuarioModel usuario, Guid sessaoId, IEnumerable<Claim> claimsExtras);

        int TempoVidaMinutos { get; }
    }
}
