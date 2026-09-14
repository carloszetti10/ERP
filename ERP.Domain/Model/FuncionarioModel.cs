namespace ERP.Domain.Model
{
    public class FuncionarioModel
    {

        public long Id { get; private set; }
        public long EmpresaId { get; set; }
        public string UsuarioId { get; set; }

        public string Nome { get; private set; } = string.Empty;


        // Relacionamentos
        public EmpresaModel Empresa { get; set; } = null!;
        public UsuarioModel Usuario { get; set; }

        public ICollection<FuncionarioLojaModel> FuncionarioLojas { get; set; } = new List<FuncionarioLojaModel>();

        protected FuncionarioModel() { }

        public FuncionarioModel(
            string nome,
            string usuarioId,
            long empresaId)
        {
            Nome = nome;
            UsuarioId = usuarioId;
            EmpresaId = empresaId;

        }

        public void AtualizarNome(string nome)
        {
            Nome = nome;
        }

        public List<long> RetornarIdVinculoLojas()
        {
            return FuncionarioLojas.Select(x => x.Id).ToList();
        }
    }
}

