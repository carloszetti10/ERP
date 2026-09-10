using ERP.Application.ZDTOS.FuncionarioLoja;
using ERP.Domain.DTOs.FuncionarioLoja;
using ERP.Domain.Model;

namespace ERP.Application.FuncionarioLoja
{
    public class FuncionarioLojaMapper
    {
        public FuncionarioLojaDto ParaDto(FuncionarioLojaModel model)
        {
            return new FuncionarioLojaDto
            {
                Id = model.Id,
                FuncionarioId = model.FuncionarioId,
                FuncionarioNome = model.Funcionario.Nome,
                LojaId = model.LojaId,
                LojaNome = model.Loja.Nome,
                Ativo = model.Ativo
            };
        }

        public FuncionarioLojaModel ParaModel(CriarFuncionarioLojaDto dto, long empresaId)
        {
            return new FuncionarioLojaModel(dto.FuncionarioId, dto.LojaId, empresaId);
        }

        public List<FuncionarioLojaDto> ParaListaDto(
            List<FuncionarioLojaModel> models)
        {
            return models
                .Select(ParaDto)
                .ToList();
        }

        public FuncionarioLojaModel ParaModel(FuncionarioLojaDto dto, long idEmpresa)
        {
            return new FuncionarioLojaModel(dto.Id, dto.FuncionarioId, dto.LojaId, idEmpresa, dto.Ativo);
        }
    }
}