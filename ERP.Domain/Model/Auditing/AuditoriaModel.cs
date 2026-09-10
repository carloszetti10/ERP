using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Model.Auditing
{
    public class AuditoriaModel
    {
        public long Id { get; set; }
        public string? UsuarioId { get; set; }
        public long? FuncionarioId { get; set; }
        public long? EmpresaId { get; set; }
        public long? LojaId { get; set; }
        public TipoAcaoAuditoria Acao { get; set; }
        public string Entidade { get; set; } = null!;
        public string RegistroId { get; set; } = null!;
        public DateTime DataHora { get; set; }
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
        public string? Jti { get; set; }
        public string? DadosAnteriores { get; set; }
        public string? DadosNovos { get; set; }
    }
}
