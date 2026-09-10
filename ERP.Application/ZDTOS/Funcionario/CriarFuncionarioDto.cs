
using ERP.Application.ZHelpers.Validation.Attributes;
using ERP.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ERP.Application.ZDTOS.Funcionario
{
    public class CriarFuncionarioDto
    {
        [Required(ErrorMessage = "É obrigatório preencher o campo Nome.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "É obrigatório preencher o campo userName.")]
        public string UserName { get; set; } = string.Empty;

        [EmailValido]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "É obrigatório preencher o campo senha.")]
        public string Senha { get; set; } = string.Empty;

        public TipoUsuario TipoUsuario { get; set; }

        [Required(ErrorMessage = "Loja e obrigatória")]
        public long idLoja { get; set; }
    }
}
