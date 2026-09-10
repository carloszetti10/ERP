
using ERP.Application.ZHelpers.Validation.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ERP.Application.ZDTOS.Usuario
{
  
    public class AtualizarUsuarioDto
    {
        [Required(ErrorMessage = "É obrigatório preencher o campo userName.")]
        public string UserName { get; set; } = string.Empty;

        [EmailValido]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;
    }
}
