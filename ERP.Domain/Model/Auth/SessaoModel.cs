using ERP.Domain.Model;

namespace ERP.Domain.Model.Auth
{
    /// <summary>
    /// Representa uma sessão de login ativa (ou já encerrada) de um Usuario.
    /// Uma sessão pode ter vários RefreshTokenModel ao longo do tempo (um por rotação),
    /// mas só o mais recente e não revogado é válido pra usar.
    /// Existe pra permitir listar "onde estou logado" e revogar 1 sessão específica
    /// sem afetar as outras (ex.: deslogar de um celular perdido).
    /// </summary>
    public class SessaoModel
    {
        public Guid Id { get; set; }

        public string UsuarioId { get; set; } = null!;
        public UsuarioModel Usuario { get; set; } = null!;

        // Contexto multiloja da sessão. Fica nulo pra usuários sem Funcionario vinculado
        // (ex.: o ADM do seed, que continua operando no modelo antigo, sem empresa/loja).
        // LojaAtualId também fica nulo entre "login validado" e "loja escolhida" quando o
        // funcionário tem mais de uma loja (ver AuthService.LoginAsync / SelecionarLojaAsync).
        public long? FuncionarioId { get; set; }
        public FuncionarioModel? Funcionario { get; set; }

        public long? EmpresaId { get; set; }
        public EmpresaModel? Empresa { get; set; }

        public long? LojaAtualId { get; set; }
        public LojaModel? LojaAtual { get; set; }

        public DateTime CriadoEm { get; set; }
        public DateTime UltimoUsoEm { get; set; }

        // Expiração absoluta da sessão (independe de o usuário ficar renovando o token).
        // Passado esse prazo, obrigatoriamente precisa logar de novo.
        public DateTime ExpiraEm { get; set; }

        public DateTime? RevogadoEm { get; set; }

        // Ex.: "Logout", "LogoutTodas", "TokenReutilizadoDetectado", "ExpirouAbsoluto", "RevogadaManualmente"
        public string? MotivoRevogacao { get; set; }

        public string? IpCriacao { get; set; }
        public string? UserAgent { get; set; }

        public ICollection<RefreshTokenModel> RefreshTokens { get; set; } = new List<RefreshTokenModel>();

        public bool EstaValida(DateTime agoraUtc) => RevogadoEm is null && ExpiraEm > agoraUtc;
    }
}
