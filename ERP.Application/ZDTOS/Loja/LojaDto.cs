using ERP.Application.ZHelpers.Validation.Attributes;
using ERP.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.DTOs.Loja
{
    public class LojaDto
    {
        public long Id { get; set; }
        public long EmpresaId { get; set; }
        public string? RazaoSocial { get; set; }
        public string Nome { get; set; } = string.Empty;
        public TipoPessoaEnum TipoPessoa { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string? Telefone { get; set; }
        public string? Email { get; set; }
        public string? CEP { get; set; }
        public string? Cidade { get; set; }
        public string? Rua { get; set; }
        public string? UF { get; set; }
        public bool Ativo { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}