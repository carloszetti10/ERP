using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.ZDTOS.Empresa
{
    public class ResultadoPaginadoEmpresaDto
    {
        public List<EmpresaDto> Itens { get; set; } = new();

        public int Pagina { get; set; }

        public int TamanhoPagina { get; set; }

        public int TotalItens { get; set; }

        public int TotalPaginas { get; set; }
    }
}
