using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Model
{
    public class EmpresaModel
    {
        public long Id { get; set; }

        public string Nome { get; set; }
        public DateTime DataCadastro { get; set; }
        public ICollection<LojaModel> Lojas { get; set; } = new List<LojaModel>();
        public ICollection<FuncionarioModel> Funcionarios { get; set; } = new List<FuncionarioModel>();
        public ICollection<FuncionarioLojaModel> FuncionarioLojas { get; set; } = new List<FuncionarioLojaModel>();

        public bool Ativo { get; set; }

    

        public EmpresaModel(string nome)
        {
            Ativo = true;
            Nome = nome;
            DataCadastro = DateTime.UtcNow;
        }

        protected EmpresaModel()
        {
        }
    }
}
