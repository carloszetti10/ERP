namespace ERP.Application.ZDTOS.Funcionario
{
    public class FuncionarioDto
    {
        public long Id { get; set; }

        public string Nome { get; set; }

        public string UsuarioId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Ativo { get; set; }

        public List<long> idVinculosLoja { get; set; }
    }
}
