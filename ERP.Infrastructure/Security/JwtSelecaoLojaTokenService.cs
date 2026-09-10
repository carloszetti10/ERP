using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ERP.Application.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ERP.Infrastructure.Security
{
    public class JwtSelecaoLojaTokenService : ISelecaoLojaTokenService
    {
        // Nome do claim customizado que reforça a finalidade do token (defesa em profundidade
        // além da audience — mesmo que a validação de audience falhe por algum motivo, este
        // claim ainda deixa claro que o token não é um Access Token comum).
        private const string ClaimFinalidade = "finalidade";
        private const string ValorFinalidadeSelecaoLoja = "SelecaoLoja";

        private readonly JwtOptions _jwtOptions;
        private readonly AuthOptions _authOptions;

        public JwtSelecaoLojaTokenService(IOptions<JwtOptions> jwtOptions, IOptions<AuthOptions> authOptions)
        {
            _jwtOptions = jwtOptions.Value;
            _authOptions = authOptions.Value;
        }

        public string GerarToken(string usuarioId, long funcionarioId, long empresaId)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuarioId),
                new("funcionarioId", funcionarioId.ToString()),
                new("empresaId", empresaId.ToString()),
                new(ClaimFinalidade, ValorFinalidadeSelecaoLoja),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.AudienceSelecaoLoja, // audience diferente do Access Token normal
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_authOptions.SelecaoLojaMinutos),
                signingCredentials: credenciais);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public (string UsuarioId, long FuncionarioId, long EmpresaId)? ValidarToken(string tokenBruto)
        {
            var handler = new JwtSecurityTokenHandler();
            var parametros = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _jwtOptions.Issuer,

                // Só aceita a audience específica deste token temporário — um Access Token normal (audience principal) é rejeitado aqui, e vice-versa.
                ValidateAudience = true,
                ValidAudience = _jwtOptions.AudienceSelecaoLoja,

                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey)),

                //token  vida curta
                ClockSkew = TimeSpan.Zero
            };

            ClaimsPrincipal principal;
            try
            {
                principal = handler.ValidateToken(tokenBruto, parametros, out _);
            }
            catch
            {
                return null;
            }

            var finalidade = principal.FindFirstValue(ClaimFinalidade);
            if (finalidade != ValorFinalidadeSelecaoLoja)
                return null;

            //var usuarioId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var usuarioId =principal.FindFirstValue(JwtRegisteredClaimNames.Sub)?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
            var funcionarioIdRaw = principal.FindFirstValue("funcionarioId");
            var empresaIdRaw = principal.FindFirstValue("empresaId");

            if (usuarioId is null
                || !long.TryParse(funcionarioIdRaw, out var funcionarioId)
                || !long.TryParse(empresaIdRaw, out var empresaId))
                return null;

            return (usuarioId, funcionarioId, empresaId);
        }
    }
}
