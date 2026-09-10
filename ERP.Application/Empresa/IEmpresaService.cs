using ERP.Application.ZDTOS.Empresa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Empresa
{
    public interface IEmpresaService
    {
        Task<EmpresaDto> CriarEmpresaAsync(CriarEmpresaDto dto);
        Task<EmpresaDto?> BuscarEmpresaPorIdAsync(long id);
        Task<List<EmpresaDto>> ListarEmpresasAsync();
        Task<EmpresaDto> AtualizarEmpresaAsync(long id, AtualizarEmpresaDto dto);
        Task RemoverEmpresaAsync(long id);
        Task<ResultadoPaginadoEmpresaDto> ListarEmpresasPaginadoAsync(FiltroEmpresaDto filtro);
    }
}
