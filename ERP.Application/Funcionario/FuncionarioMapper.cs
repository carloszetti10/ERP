

using ERP.Application.ZDTOS.Funcionario;
using ERP.Domain.Model;

namespace ERP.Application.Funcionario
{
    public static class FuncionarioMapper
    {
        public static FuncionarioModel ParaModel(CriarFuncionarioDto dto, string usuarioId,long empresaId)
        {
            return new FuncionarioModel(
                dto.Nome,
                usuarioId,
                empresaId
            );
        }

        public static FuncionarioDto ParaDto(FuncionarioModel model)
        {
            return new FuncionarioDto
            {
                Id = model.Id,
                Nome = model.Nome,
                UsuarioId = model.UsuarioId,
                UserName = model.Usuario?.UserName ?? string.Empty,
                Email = model.Usuario?.Email ?? string.Empty,
                Ativo = model.Usuario?.Ativo ?? false,
                idVinculosLoja = model.RetornarIdVinculoLojas()

            };
        }
    }
}
