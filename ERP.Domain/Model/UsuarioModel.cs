
using Microsoft.AspNetCore.Identity;

namespace ERP.Domain.Model
{
    public class UsuarioModel : IdentityUser
    {
        public bool Ativo { get; set; } = true;

        public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

        public FuncionarioModel? Funcionario { get; set; }
    }
}
