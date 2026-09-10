namespace ERP.Domain.Model.Auth
{
    /// <summary>
    /// Registro de cada tentativa de login (sucesso ou falha). Usado pra:
    /// - bloquear temporariamente um e-mail depois de X falhas seguidas (ver AuthService.LoginAsync)
    /// - auditoria/investigação em caso de suspeita de ataque de força bruta
    /// Guardamos o HASH do e-mail (não o e-mail em texto puro) por privacidade,
    /// já que essa tabela cresce muito e fica exposta a consultas de auditoria.
    /// </summary>
    public class TentativaLoginModel
    {
        public Guid Id { get; set; }

        public string EmailHash { get; set; } = null!;

        // Nulo quando o e-mail nem existe na base (evita revelar se o e-mail existe ou não).
        public string? UsuarioId { get; set; }
        public UsuarioModel? Usuario { get; set; }

        public bool Sucesso { get; set; }

        // Ex.: "Sucesso", "CredencialInvalida", "UsuarioInativo", "BloqueadoTemporariamente"
        public string Motivo { get; set; } = null!;

        public string? Ip { get; set; }

        public DateTime CriadoEm { get; set; }
    }
}
