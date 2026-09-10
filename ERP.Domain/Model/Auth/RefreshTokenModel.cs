namespace ERP.Domain.Model.Auth
{
    /// <summary>
    /// Refresh token com ROTAÇÃO: a cada uso, o token atual é marcado como usado/substituído
    /// e um novo é criado, todos ligados pelo mesmo FamilyId. Se algum dia alguém tentar usar
    /// um token que já foi substituído (ou seja, um token "velho" que vazou), isso é sinal de
    /// roubo — o serviço de auth deve revogar a FAMÍLIA INTEIRA (todos os tokens daquela sessão),
    /// derrubando o invasor e o dono legítimo, que precisa logar de novo.
    ///
    /// Nunca guardamos o token em texto puro no banco — só o hash (SHA-256) dele.
    /// </summary>
    public class RefreshTokenModel
    {
        public Guid Id { get; set; }

        public Guid SessaoId { get; set; }
        public SessaoModel Sessao { get; set; } = null!;

        // SHA-256 do token em hexadecimal (64 caracteres). Ver OS.Domain.Seguranca.RefreshTokenHasher.
        public string TokenHash { get; set; } = null!;

        // Mesmo valor em todos os tokens gerados a partir do login original desta sessão.
        public Guid FamilyId { get; set; }

        // Encadeamento da rotação: aponta pro token que este substituiu / que o substituiu.
        public Guid? TokenAnteriorId { get; set; }
        public Guid? SubstituidoPorId { get; set; }

        public DateTime CriadoEm { get; set; }
        public DateTime ExpiraEm { get; set; }
        public DateTime? UsadoEm { get; set; }
        public DateTime? RevogadoEm { get; set; }

        // Ex.: "Rotacionado", "ReusoDetectado", "Logout", "LogoutTodas"
        public string? MotivoRevogacao { get; set; }

        public bool EstaValido(DateTime agoraUtc) =>
            UsadoEm is null && RevogadoEm is null && ExpiraEm > agoraUtc;
    }
}
