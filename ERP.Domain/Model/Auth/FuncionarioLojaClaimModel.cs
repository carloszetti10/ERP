using ERP.Domain.Model;


namespace ERP.Domain.Model.Auth
{
    public class FuncionarioLojaClaimModel
    {
        public long Id { get; set; }

        public long FuncionarioLojaId { get; set; }
        public FuncionarioLojaModel FuncionarioLoja { get; set; } = null!;
        public string Tipo { get; set; } = "Permissao";
        public string Valor { get; set; } = null!;
        protected FuncionarioLojaClaimModel() { }
        public FuncionarioLojaClaimModel(long funcionarioLojaId, string valor, string tipo = "Permissao")
        {
            
            FuncionarioLojaId = funcionarioLojaId;
            Valor = valor;
            Tipo = tipo;
        }
    }
}
