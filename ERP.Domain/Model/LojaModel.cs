using ERP.Domain.Enums;
using ERP.Domain.Model.Auditing;

namespace ERP.Domain.Model
{
    public class LojaModel : IAuditable
    {
        public long Id { get; set; }

        // FK
        public long EmpresaId { get; set; }
        public string? RazaoSocial { get; set; }
        public string Nome { get; set; } = null!;
        public TipoPessoaEnum TipoPessoa { get; set; }
        public string Documento { get; set; } = null!;
        public string? Telefone { get; set; }
        public string? Email { get; set; } 
        public string? CEP { get; set; }
        public string? Cidade { get; set; } 
        public string? Rua { get; set; } 
        public string? UF { get; set; } 
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }

        // Navegação
        public EmpresaModel Empresa { get; set; } = null!;
        public ICollection<FuncionarioLojaModel> FuncionarioLojas { get; set; } = new List<FuncionarioLojaModel>();

        protected LojaModel() { }

        public LojaModel(long empresaId, string nome, string documento)
        {
            EmpresaId = empresaId;
            Nome = nome;
            Documento = documento;
            Ativo = true;
            DataCadastro = DateTime.UtcNow;
        }

        public IEnumerable<string>? CamposAuditaveis => new[] { "Id","Nome", "RazaoSocial", "Documento", "EmpresaId" };


    }
}
