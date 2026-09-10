using ERP.Application.Funcionario;
using ERP.Application.FuncionarioLoja;
using ERP.Application.Usuario;
using ERP.Application.ZDTOS.Auth;
using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.DTOs.FuncionarioLoja;
using ERP.Domain.Excecoes;
using ERP.Domain.Model;
using ERP.Domain.Model.Auth;
using ERP.Domain.Seguranca;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace ERP.Application.Auth
{

    public class AuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly IFuncionarioLojaService _funcionarioLojaService;
        private readonly ISessaoRepository _sessaoRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITentativaLoginRepository _tentativaLoginRepository;
        private readonly IEventoSegurancaRepository _eventoSegurancaRepository;
        private readonly IAccessTokenService _accessTokenService;
        private readonly ISelecaoLojaTokenService _selecaoLojaTokenService;
        private readonly UserManager<UsuarioModel> _userManager;
        private readonly AuthOptions _options;

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IFuncionarioRepository funcionarioRepository,
            IFuncionarioLojaService funcionarioLojaService,
            ISessaoRepository sessaoRepository,
            IRefreshTokenRepository refreshTokenRepository,
            ITentativaLoginRepository tentativaLoginRepository,
            IEventoSegurancaRepository eventoSegurancaRepository,
            IAccessTokenService accessTokenService,
            ISelecaoLojaTokenService selecaoLojaTokenService,
            IOptions<AuthOptions> options,
            UserManager<UsuarioModel> userManager)
        {
            _usuarioRepository = usuarioRepository;
            _funcionarioRepository = funcionarioRepository;
            _funcionarioLojaService = funcionarioLojaService;
            _sessaoRepository = sessaoRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _tentativaLoginRepository = tentativaLoginRepository;
            _eventoSegurancaRepository = eventoSegurancaRepository;
            _accessTokenService = accessTokenService;
            _selecaoLojaTokenService = selecaoLojaTokenService;
            _options = options.Value;
            _userManager = userManager;

        }

        public async Task<LoginResultadoDto> LoginAsync(string usuarioOuEmail, string senha, string? ip, string? userAgent)
        {
            var agora = DateTime.UtcNow;
            var emailHash = HashSimples(usuarioOuEmail.Trim().ToLowerInvariant());

            var falhasRecentes = await _tentativaLoginRepository.ContarFalhasRecentes(
                emailHash, TimeSpan.FromMinutes(_options.LoginJanelaMinutos), agora);

            if (falhasRecentes >= _options.LoginFalhasLimite)
            {
                await RegistrarTentativa(emailHash, null, false, "BloqueadoTemporariamente", ip, agora);
                await RegistrarEvento(null, null, "LoginFalha", "Negado", ip, agora);
                throw AutenticacaoException.BloqueadoTemporariamente(_options.LoginBloqueioMinutos);
            }

            var usuario = await _usuarioRepository.BuscarPeloUserEmail(usuarioOuEmail);
            var senhaValida = usuario is not null && await _usuarioRepository.ValidarSenha(usuario, senha);

            if (usuario is null || !senhaValida)
            {
                await RegistrarTentativa(emailHash, usuario?.Id, false, "CredencialInvalida", ip, agora);
                await RegistrarEvento(usuario?.Id, null, "LoginFalha", "Falha", ip, agora);
                throw AutenticacaoException.CredenciaisInvalidas();
            }

            if (!usuario.Ativo)
            {
                await RegistrarTentativa(emailHash, usuario.Id, false, "UsuarioInativo", ip, agora);
                await RegistrarEvento(usuario.Id, null, "LoginFalha", "Negado", ip, agora);
                throw AutenticacaoException.UsuarioInativo();
            }

            await RegistrarTentativa(emailHash, usuario.Id, true, "Sucesso", ip, agora);

            
            var funcionario = await _funcionarioRepository.BuscarPorUsuarioId(usuario.Id);

            if (funcionario is null)
            {
                var sessaoSemContexto = await CriarSessao(usuario, funcionarioId: null, empresaId: null, lojaId: null, ip, userAgent, agora);
                var loginSemContexto = await FinalizarLogin(usuario, sessaoSemContexto, agora);
                await RegistrarEvento(usuario.Id, sessaoSemContexto.Id, "LoginSucesso", "Sucesso", ip, agora);
                return new LoginResultadoDto { RequerSelecaoLoja = false, Login = loginSemContexto };
            }

            var lojas = await _funcionarioLojaService.ListarLojasAtivasDoFuncionario(funcionario.Id);

            if (lojas.Count == 0)
            {
                await RegistrarEvento(usuario.Id, null, "LoginFalha", "Negado", ip, agora);
                throw AutenticacaoException.FuncionarioSemLoja();
            }

            if (lojas.Count == 1)
            {
                
                var sessao = await CriarSessao(usuario, funcionario.Id, funcionario.EmpresaId, lojas[0].Id, ip, userAgent, agora);
                var login = await FinalizarLogin(usuario, sessao, agora);
                await RegistrarEvento(usuario.Id, sessao.Id, "LoginSucesso", "Sucesso", ip, agora);
                return new LoginResultadoDto { RequerSelecaoLoja = false, Login = login };
            }

            
            var tokenSelecaoLoja = _selecaoLojaTokenService.GerarToken(usuario.Id, funcionario.Id, funcionario.EmpresaId);
            await RegistrarEvento(usuario.Id, null, "LoginAguardandoSelecaoLoja", "Sucesso", ip, agora);

            return new LoginResultadoDto
            {
                RequerSelecaoLoja = true,
                TokenSelecaoLoja = tokenSelecaoLoja,
                LojasDisponiveis = lojas.Select(l => new LojaDisponivelDto { Id = l.Id, Nome = l.Nome }).ToList()
            };
        }

        public async Task<LoginResponseDto> SelecionarLojaAsync(string? tokenSelecaoLojaBruto, long lojaId, string? ip, string? userAgent)
        {
            var agora = DateTime.UtcNow;

            if (string.IsNullOrWhiteSpace(tokenSelecaoLojaBruto))
                throw AutenticacaoException.TokenSelecaoLojaInvalido();

            var dadosToken = _selecaoLojaTokenService.ValidarToken(tokenSelecaoLojaBruto);
            if (dadosToken is null)
                throw AutenticacaoException.TokenSelecaoLojaInvalido();

            var (usuarioId, funcionarioId, empresaId) = dadosToken.Value;


            var vinculo = await _funcionarioLojaService.BuscarVinculoAtivoDoFuncionario(funcionarioId, lojaId, empresaId);
            if (vinculo is null)
            {
                await RegistrarEvento(usuarioId, null, "SelecaoLojaNegada", "Negado", ip, agora);
                throw AutenticacaoException.LojaInvalida();
            }

            var usuario = await _usuarioRepository.BuscarPorId(usuarioId)
                ?? throw AutenticacaoException.TokenSelecaoLojaInvalido();

            var sessao = await CriarSessao(usuario, funcionarioId, empresaId, lojaId, ip, userAgent, agora);
            var login = await FinalizarLogin(usuario, sessao, agora);

            await RegistrarEvento(usuarioId, sessao.Id, "LoginSucesso", "Sucesso", ip, agora);

            return login;
        }

        public async Task<TrocarLojaResponseDto> TrocarLojaAsync(string usuarioId, Guid sessaoId, long novaLojaId, string? ip)
        {
            var agora = DateTime.UtcNow;

            var sessao = await _sessaoRepository.BuscarPorId(sessaoId);
            if (sessao is null || sessao.UsuarioId != usuarioId || !sessao.EstaValida(agora))
                throw AutenticacaoException.SessaoInvalida();

          
            if (sessao.FuncionarioId is null || sessao.EmpresaId is null)
                throw AutenticacaoException.SessaoSemContextoLoja();

      
            var vinculo = await _funcionarioLojaService.BuscarVinculoAtivoDoFuncionario(sessao.FuncionarioId.Value, novaLojaId, sessao.EmpresaId.Value);
            if (vinculo is null)
            {
                await RegistrarEvento(usuarioId, sessaoId, "TrocaLojaNegada", "Negado", ip, agora);
                throw AutenticacaoException.LojaInvalida();
            }

            await _sessaoRepository.AtualizarLojaAtual(sessaoId, novaLojaId);
            sessao.LojaAtualId = novaLojaId; // reflete localmente pra GerarAccessToken usar o valor novo sem reconsultar

            var usuario = await _usuarioRepository.BuscarPorId(usuarioId)
                ?? throw AutenticacaoException.SessaoInvalida();

  
            var accessToken = await GerarAccessToken(usuario, sessao);

            await RegistrarEvento(usuarioId, sessaoId, "TrocaLojaSucesso", "Sucesso", ip, agora);

            return new TrocarLojaResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = _options.AccessTokenMinutos * 60
            };
        }

      

        public async Task<RefreshResponseDto> RefreshAsync(string? refreshTokenBruto, string? ip)
        {
            var agora = DateTime.UtcNow;

            if (string.IsNullOrWhiteSpace(refreshTokenBruto))
                throw AutenticacaoException.RefreshTokenInvalido();

            var hash = RefreshTokenHasher.CalcularHash(refreshTokenBruto);
            var tokenAtual = await _refreshTokenRepository.BuscarPorHash(hash);

            if (tokenAtual is null)
                throw AutenticacaoException.RefreshTokenInvalido();

            if (tokenAtual.UsadoEm is not null || tokenAtual.RevogadoEm is not null)
            {
                await _refreshTokenRepository.RevogarFamilia(tokenAtual.FamilyId, "ReusoDetectado");
                await _sessaoRepository.Revogar(tokenAtual.SessaoId, "TokenReutilizadoDetectado");
                await RegistrarEvento(tokenAtual.Sessao?.UsuarioId, tokenAtual.SessaoId, "RefreshTokenReusoDetectado", "Negado", ip, agora);
                throw AutenticacaoException.ReusoDetectado();
            }

            if (!tokenAtual.EstaValido(agora))
                throw AutenticacaoException.RefreshTokenExpirado();

            var sessao = tokenAtual.Sessao ?? await _sessaoRepository.BuscarPorId(tokenAtual.SessaoId);
            if (sessao is null || !sessao.EstaValida(agora))
                throw AutenticacaoException.SessaoInvalida();

            var (novoTokenBruto, novoHash) = RefreshTokenHasher.Gerar();
            var novoToken = new RefreshTokenModel
            {
                Id = Guid.NewGuid(),
                SessaoId = sessao.Id,
                TokenHash = novoHash,
                FamilyId = tokenAtual.FamilyId,
                TokenAnteriorId = tokenAtual.Id,
                CriadoEm = agora,
                ExpiraEm = agora.AddDays(_options.RefreshTokenDias)
            };
            await _refreshTokenRepository.Criar(novoToken);
            await _refreshTokenRepository.Rotacionar(tokenAtual.Id, novoToken.Id, agora);
            await _sessaoRepository.AtualizarUltimoUso(sessao.Id, agora);

            var usuario = await _usuarioRepository.BuscarPorId(sessao.UsuarioId)
                ?? throw AutenticacaoException.SessaoInvalida();

  
            var accessToken = await GerarAccessToken(usuario,sessao);

            await RegistrarEvento(usuario.Id, sessao.Id, "RefreshRealizado", "Sucesso", ip, agora);

            return new RefreshResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = _options.AccessTokenMinutos * 60,
                RefreshTokenBruto = novoTokenBruto,
                SessaoExpiraEmUtc = sessao.ExpiraEm
            };
        }

        public async Task LogoutAsync(string? refreshTokenBruto, string? ip)
        {
            if (string.IsNullOrWhiteSpace(refreshTokenBruto)) return;

            var hash = RefreshTokenHasher.CalcularHash(refreshTokenBruto);
            var token = await _refreshTokenRepository.BuscarPorHash(hash);
            if (token is null) return;

            await _sessaoRepository.Revogar(token.SessaoId, "Logout");
            await RegistrarEvento(token.Sessao?.UsuarioId, token.SessaoId, "Logout", "Sucesso", ip, DateTime.UtcNow);
        }

        public async Task LogoutTodasAsync(string usuarioId, Guid sessaoAtualId, string? ip)
        {
            await _sessaoRepository.RevogarTodasDoUsuario(usuarioId, "LogoutTodas", exceto: null);
            await RegistrarEvento(usuarioId, sessaoAtualId, "LogoutTodas", "Sucesso", ip, DateTime.UtcNow);
        }

        public async Task<List<SessaoDto>> ListarSessoesAsync(string usuarioId, Guid sessaoAtualId)
        {
            var agora = DateTime.UtcNow;
            var sessoes = await _sessaoRepository.ListarAtivasDoUsuario(usuarioId, agora);

            return sessoes.Select(s => new SessaoDto
            {
                Id = s.Id,
                CriadoEm = s.CriadoEm,
                UltimoUsoEm = s.UltimoUsoEm,
                ExpiraEm = s.ExpiraEm,
                Ip = s.IpCriacao,
                UserAgent = s.UserAgent,
                Atual = s.Id == sessaoAtualId
            }).ToList();
        }

        public async Task RevogarSessaoAsync(string usuarioId, Guid sessaoAlvoId, string? ip)
        {
            var sessao = await _sessaoRepository.BuscarPorId(sessaoAlvoId);
            if (sessao is null || sessao.UsuarioId != usuarioId)
                throw AutenticacaoException.SessaoNaoEncontrada();

            await _sessaoRepository.Revogar(sessaoAlvoId, "RevogadaManualmente");
            await RegistrarEvento(usuarioId, sessaoAlvoId, "SessaoRevogada", "Sucesso", ip, DateTime.UtcNow);
        }
        private async Task<SessaoModel> CriarSessao(
            UsuarioModel usuario, long? funcionarioId, long? empresaId, long? lojaId,
            string? ip, string? userAgent, DateTime agora)
        {
            var sessao = new SessaoModel
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuario.Id,
                FuncionarioId = funcionarioId,
                EmpresaId = empresaId,
                LojaAtualId = lojaId,
                CriadoEm = agora,
                UltimoUsoEm = agora,
                ExpiraEm = agora.AddDays(_options.SessaoDias),
                IpCriacao = ip,
                UserAgent = userAgent
            };
            await _sessaoRepository.Criar(sessao);
            return sessao;
        }

        private async Task<LoginResponseDto> FinalizarLogin(UsuarioModel usuario, SessaoModel sessao, DateTime agora)
        {
            var (tokenBruto, tokenHash) = RefreshTokenHasher.Gerar();
            var refreshToken = new RefreshTokenModel
            {
                Id = Guid.NewGuid(),
                SessaoId = sessao.Id,
                TokenHash = tokenHash,
                FamilyId = Guid.NewGuid(),
                CriadoEm = agora,
                ExpiraEm = agora.AddDays(_options.RefreshTokenDias)
            };
            await _refreshTokenRepository.Criar(refreshToken);

            var accessToken = await GerarAccessToken(usuario, sessao);

            return new LoginResponseDto
            {
                AccessToken = accessToken,
                ExpiresIn = _options.AccessTokenMinutos * 60,
                UsuarioId = usuario.Id,
                UserName = usuario.UserName!,
                Email = usuario.Email!,
                RefreshTokenBruto = tokenBruto,
                SessaoExpiraEmUtc = sessao.ExpiraEm
            };
        }

       

        private async Task<string> GerarAccessToken(UsuarioModel usuario, SessaoModel sessao)
        {
            var claims = new List<Claim>();

            if (sessao.FuncionarioId is not null && sessao.EmpresaId is not null && sessao.LojaAtualId is not null)
            {
                claims.Add(new Claim("funcionarioId",sessao.FuncionarioId.Value.ToString()));

                claims.Add(new Claim("empresaId",sessao.EmpresaId.Value.ToString()));

                claims.Add(new Claim("lojaId",sessao.LojaAtualId.Value.ToString()));

                var vinculo =await _funcionarioLojaService.BuscarVinculoAtivoDoFuncionario(sessao.FuncionarioId.Value,sessao.LojaAtualId.Value, sessao.EmpresaId.Value);

                if (vinculo is not null)
                {
                    var permissoes =await _funcionarioLojaService.BuscarPermissoesFuncionarioSelecionado(vinculo.Id);

                    claims.AddRange(permissoes.Select(p => new Claim("Permissao", p)));
                }
            }

            // Busca as Roles que o usuário possui no ASP.NET Identity
            var roles = await _userManager.GetRolesAsync(usuario);

            // Adiciona as Roles do Identity como Claims no JWT
            claims.AddRange(roles.Select( role => new Claim(ClaimTypes.Role, role)));


            return _accessTokenService.GerarToken(usuario, sessao.Id, claims);
        }

        private Task RegistrarTentativa(string emailHash, string? usuarioId, bool sucesso, string motivo, string? ip, DateTime agora) =>
            _tentativaLoginRepository.Registrar(new TentativaLoginModel
            {
                Id = Guid.NewGuid(),
                EmailHash = emailHash,
                UsuarioId = usuarioId,
                Sucesso = sucesso,
                Motivo = motivo,
                Ip = ip,
                CriadoEm = agora
            });

        private Task RegistrarEvento(string? usuarioId, Guid? sessaoId, string tipoEvento, string resultado, string? ip, DateTime agora) =>
            _eventoSegurancaRepository.Registrar(new EventoSegurancaModel
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                SessaoId = sessaoId,
                TipoEvento = tipoEvento,
                Resultado = resultado,
                Ip = ip,
                CriadoEm = agora
            });

        // Mesmo algoritmo (SHA-256) usado no RefreshTokenHasher, só que pra e-mail — não precisa ser reversível, só consistente pra bater com tentativas anteriores.
        private static string HashSimples(string valor)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(valor));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
