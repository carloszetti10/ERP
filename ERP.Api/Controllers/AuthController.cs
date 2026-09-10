using System.Security.Claims;
using ERP.Application.Auth;
using ERP.Application.ZDTOS.Auth;
using ERP.Domain.Excecoes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;


namespace ERP.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly AuthOptions _options;
        private readonly IWebHostEnvironment _environment;

        public AuthController(AuthService authService, IOptions<AuthOptions> options, IWebHostEnvironment environment)
        {
            _authService = authService;
            _options = options.Value;
            _environment = environment;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            try
            {
                var resultado = await _authService.LoginAsync(request.UsuarioOuEmail, request.Senha, ObterIp(), ObterUserAgent());

                if (resultado.RequerSelecaoLoja)
                {
                    return Ok(new
                    {
                        requerSelecaoLoja = true,
                        tokenSelecaoLoja = resultado.TokenSelecaoLoja,
                        lojasDisponiveis = resultado.LojasDisponiveis
                    });
                }

                var login = resultado.Login!;
                SetarCookieRefresh(login.RefreshTokenBruto, login.SessaoExpiraEmUtc);

               
                return Ok(new
                {
                    requerSelecaoLoja = false,
                    login.AccessToken,
                    login.TokenType,
                    login.ExpiresIn,
                    login.UsuarioId,
                    login.UserName,
                    login.Email
                });
            }
            catch (AutenticacaoException ex)
            {
                return StatusCode(ex.StatusCode, new { codigo = ex.Codigo, mensagem = ex.Message });
            }
        }

        
        [HttpPost("selecionar-loja")]
        public async Task<IActionResult> SelecionarLoja([FromBody] SelecaoLojaRequestDto request)
        {
            try
            {
                var tokenSelecaoLoja = ObterTokenSelecaoLojaDoHeader();
                var login = await _authService.SelecionarLojaAsync(tokenSelecaoLoja, request.LojaId, ObterIp(), ObterUserAgent());
                SetarCookieRefresh(login.RefreshTokenBruto, login.SessaoExpiraEmUtc);

                return Ok(new
                {
                    login.AccessToken,
                    login.TokenType,
                    login.ExpiresIn,
                    login.UsuarioId,
                    login.UserName,
                    login.Email
                });
            }
            catch (AutenticacaoException ex)
            {
                return StatusCode(ex.StatusCode, new { codigo = ex.Codigo, mensagem = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("trocar-loja")]
        public async Task<IActionResult> TrocarLoja([FromBody] SelecaoLojaRequestDto request)
        {
            try
            {
                var resultado = await _authService.TrocarLojaAsync(ObterUsuarioId(), ObterSessaoId(), request.LojaId, ObterIp());
                return Ok(resultado);
            }
            catch (AutenticacaoException ex)
            {
                return StatusCode(ex.StatusCode, new { codigo = ex.Codigo, mensagem = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            try
            {
                var tokenAtual = Request.Cookies[_options.RefreshCookieNome];
                var resultado = await _authService.RefreshAsync(tokenAtual, ObterIp());
                SetarCookieRefresh(resultado.RefreshTokenBruto, resultado.SessaoExpiraEmUtc);

                return Ok(new { resultado.AccessToken, resultado.TokenType, resultado.ExpiresIn });
            }
            catch (AutenticacaoException ex)
            {
                RemoverCookieRefresh();
                return StatusCode(ex.StatusCode, new { codigo = ex.Codigo, mensagem = ex.Message });
            }
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var tokenAtual = Request.Cookies[_options.RefreshCookieNome];
            await _authService.LogoutAsync(tokenAtual, ObterIp());
            RemoverCookieRefresh();
            return NoContent();
        }

        [Authorize]
        [HttpPost("logout-todas")]
        public async Task<IActionResult> LogoutTodas()
        {
            await _authService.LogoutTodasAsync(ObterUsuarioId(), ObterSessaoId(), ObterIp());
            RemoverCookieRefresh();
            return NoContent();
        }

        [Authorize]
        [HttpGet("sessoes")]
        public async Task<IActionResult> Sessoes()
        {
            var sessoes = await _authService.ListarSessoesAsync(ObterUsuarioId(), ObterSessaoId());
            return Ok(sessoes);
        }

        [Authorize]
        [HttpDelete("sessoes/{sessaoId:guid}")]
        public async Task<IActionResult> RevogarSessao(Guid sessaoId)
        {
            try
            {
                await _authService.RevogarSessaoAsync(ObterUsuarioId(), sessaoId, ObterIp());
                if (sessaoId == ObterSessaoId()) RemoverCookieRefresh();
                return NoContent();
            }
            catch (AutenticacaoException ex)
            {
                return StatusCode(ex.StatusCode, new { codigo = ex.Codigo, mensagem = ex.Message });
            }
        }

        // Lê o token temporário do mesmo header Authorization
        private string? ObterTokenSelecaoLojaDoHeader()
        {
            var cabecalho = Request.Headers.Authorization.ToString();
            if (string.IsNullOrWhiteSpace(cabecalho) || !cabecalho.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return null;

            return cabecalho["Bearer ".Length..].Trim();
        }

        private string ObterUsuarioId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;
        private Guid ObterSessaoId() => Guid.Parse(User.FindFirstValue("sid")!);
        private string? ObterIp() => HttpContext.Connection.RemoteIpAddress?.ToString();
        private string? ObterUserAgent() => Request.Headers.UserAgent.ToString();

        private CookieOptions CookieOptions(DateTime? expira = null) => new()
        {
            HttpOnly = true,
            Secure = !_environment.IsDevelopment(),
            SameSite = SameSiteMode.Lax,
            Path = "/api/auth",
            Expires = expira
        };

        private void SetarCookieRefresh(string tokenBruto, DateTime expiraEmUtc) =>
            Response.Cookies.Append(_options.RefreshCookieNome, tokenBruto, CookieOptions(expiraEmUtc));

        private void RemoverCookieRefresh() =>
            Response.Cookies.Delete(_options.RefreshCookieNome, CookieOptions(DateTime.UnixEpoch));
    }
}
