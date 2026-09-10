using System.ComponentModel.DataAnnotations;

namespace OS.Application.ZDTOS.Usuario
{
    public class AtualizarPermissoesUsuarioDto
    {
        [Required(ErrorMessage = "É obrigatório informar a lista de permissões (pode ser vazia).")]
        public List<int> IdsPermissao { get; set; } = new();
    }
}