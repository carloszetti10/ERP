using ERP.Domain.DTOs.Loja;
using ERP.Domain.Model;

namespace ERP.Application.Loja
{
    public class LojaMapper
    {
        public LojaDto ParaDto(LojaModel loja)
        {
            return new LojaDto
            {
                Id = loja.Id,
                EmpresaId = loja.EmpresaId,
                RazaoSocial = loja.RazaoSocial,
                Nome = loja.Nome,
                TipoPessoa = loja.TipoPessoa,
                Documento = loja.Documento,
                Telefone = loja.Telefone,
                Email = loja.Email,
                CEP = loja.CEP,
                Cidade = loja.Cidade,
                Rua = loja.Rua,
                UF = loja.UF,
                Ativo = loja.Ativo,
                DataCadastro = loja.DataCadastro
            };
        }

        public LojaModel ParaModel(CriarLojaDto dto)
        {
            return new LojaModel(
                dto.EmpresaId,
                dto.Nome,
                dto.Documento)
            {
                RazaoSocial = dto.RazaoSocial,
                TipoPessoa = dto.TipoPessoa,
                Telefone = dto.Telefone,
                Email = dto.Email,
                CEP = dto.CEP,
                Cidade = dto.Cidade,
                Rua = dto.Rua,
                UF = dto.UF
            };
        }

        public void AtualizarModel(LojaModel loja,AtualizarLojaDto dto)
        {
            loja.RazaoSocial = dto.RazaoSocial;
            loja.Nome = dto.Nome;
            loja.TipoPessoa = dto.TipoPessoa;
            loja.Documento = dto.Documento;
            loja.Telefone = dto.Telefone;
            loja.Email = dto.Email;
            loja.CEP = dto.CEP;
            loja.Cidade = dto.Cidade;
            loja.Rua = dto.Rua;
            loja.UF = dto.UF;
            loja.Ativo = dto.Ativo;
        }

        public List<LojaDto> ParaListaDto(
            IEnumerable<LojaModel> lojas)
        {
            return lojas.Select(ParaDto).ToList();
        }
    }
}