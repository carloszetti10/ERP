
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ERP.Application.Auth;
using ERP.Domain.Model;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;


namespace ERP.Infrastructure.Security
{

    public class JwtAccessTokenService : IAccessTokenService
    {
        private readonly JwtOptions _options;

        public JwtAccessTokenService(IOptions<JwtOptions> options) => _options = options.Value;

        public int TempoVidaMinutos => _options.AccessTokenMinutos;

        public string GerarToken(UsuarioModel usuario, Guid sessaoId, IEnumerable<Claim> claimsExtras)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuario.Id),
                new("sid", sessaoId.ToString()), // liga o token à SessaoModel (pra revogação individual)
                new(JwtRegisteredClaimNames.Email, usuario.Email ?? string.Empty),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            claims.AddRange(claimsExtras);

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutos),
                signingCredentials: credenciais);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
