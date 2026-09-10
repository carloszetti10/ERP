using ERP.Application.ZDTOS.Empresa;
using ERP.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Empresa
{
    public class EmpresaMapper
    {
        public EmpresaDto ParaDto(EmpresaModel empresa)
        {
            return new EmpresaDto
            {
                Id = empresa.Id,
                Nome = empresa.Nome,
                DataCadastro = empresa.DataCadastro,
                Ativo = empresa.Ativo
            };
        }

        public EmpresaModel ParaModel(CriarEmpresaDto dto)
        {
            return new EmpresaModel(dto.Nome);
        }

        public void AtualizarModel(
            EmpresaModel empresa,
            AtualizarEmpresaDto dto)
        {
            empresa.Nome = dto.Nome;
            empresa.Ativo = dto.Ativo;
        }

        public List<EmpresaDto> ParaListaDto(
            IEnumerable<EmpresaModel> empresas)
        {
            return empresas
                .Select(ParaDto)
                .ToList();
        }

    }
}
