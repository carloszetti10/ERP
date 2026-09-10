using ERP.Domain.Model;

namespace ERP.Domain.Model.Auth
{

    public class EventoSegurancaModel
    {
        public Guid Id { get; set; }

        public string? UsuarioId { get; set; }
        public UsuarioModel? Usuario { get; set; }

        public Guid? SessaoId { get; set; }
        public SessaoModel? Sessao { get; set; }

        public string TipoEvento { get; set; } = null!;

        // "Sucesso", "Falha" ou "Negado"
        public string Resultado { get; set; } = null!;

        // JSON curto com detalhes extras específicos do evento
        public string? MetadadosJson { get; set; }

        public string? Ip { get; set; }

        public DateTime CriadoEm { get; set; }
    }
}
