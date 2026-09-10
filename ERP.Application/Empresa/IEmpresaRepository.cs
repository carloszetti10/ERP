using ERP.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Empresa
{
    public interface IEmpresaRepository
    {
        Task<EmpresaModel> AdicionarEmpresaAsync(EmpresaModel empresa);

        Task<EmpresaModel?> ObterEmpresaPorIdAsync(long id);

        Task<List<EmpresaModel>> ObterTodasEmpresasAsync();

        Task AtualizarEmpresaAsync(EmpresaModel empresa);

        Task RemoverEmpresaAsync(EmpresaModel empresa);

        Task<bool> ExisteEmpresaAsync(long id);

        Task<(List<EmpresaModel> Empresas, int TotalItens)> ObterEmpresasPaginadoAsync( string? nome, bool? ativo,int pagina, int tamanhoPagina);
    }
}
