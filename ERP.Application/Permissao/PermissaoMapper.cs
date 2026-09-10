

using ERP.Application.ZDTOS.Permissao;
using ERP.Domain.Model;

namespace ERP.Application.Permissao
{
    public static class PermissaoMapper
    {
        public static PermissaoDto ParaDto(PermissaoModel model)
        {
            return new PermissaoDto
            {
                Id = model.Id,
                Nome = model.Nome,
                Descricao = model.Descricao,
                Modulo = model.Modulo
            };
        }
    }
}
