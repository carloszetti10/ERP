using ERP.Application.ZHelpers.Validation.Attributes;
using ERP.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.DTOs.Loja
{
    public class AtualizarLojaDto
    {
        [Required(ErrorMessage = "A empresa é obrigatória.")]
        public long EmpresaId { get; set; }
        [StringLength(100, ErrorMessage = "A Razão Social deve ter no máximo 100 caracteres.")]
        public string? RazaoSocial { get; set; }
        [Required(ErrorMessage = "O campo de Nome / Nome Fantasia é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;
        [Required(ErrorMessage = "Tipo de Pessoa é obrigatório.")]
        public TipoPessoaEnum TipoPessoa { get; set; }
        [Required(ErrorMessage = "O documento é obrigatório.")]
        [DocumentoValido<TipoPessoaEnum>(nameof(TipoPessoa))]
        public string Documento { get; set; } = string.Empty;
        [StringLength(15, ErrorMessage = "O telefone deve ter no máximo {1} caracteres.")]
        public string? Telefone { get; set; }
        [EmailValido]
        [StringLength(254)]
        public string? Email { get; set; }
        public string? CEP { get; set; }
        [StringLength(150, ErrorMessage = "O campo Cidade deve ter no máximo {1} caracteres.")]
        public string? Cidade { get; set; }
        [StringLength(200, ErrorMessage = "O campo Cidade deve ter no máximo {1} caracteres.")]
        public string? Rua { get; set; }
        [StringLength(2, ErrorMessage = "O campo UF deve ter no máximo {1} caracteres.")]
        public string? UF { get; set; }

        public bool Ativo { get; set; }
    }
}