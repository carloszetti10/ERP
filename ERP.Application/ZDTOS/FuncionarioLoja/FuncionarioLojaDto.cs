namespace ERP.Domain.DTOs.FuncionarioLoja
{
    public class FuncionarioLojaDto
    {
        public long Id { get; set; }

        public long FuncionarioId { get; set; }
        public string FuncionarioNome { get; set; } = string.Empty;

        public long LojaId { get; set; }
        public string LojaNome { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }
}