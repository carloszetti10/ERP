using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.ZDTOS.Empresa
{
    public class FiltroEmpresaDto
    {
        public string? Nome { get; set; }

        public bool? Ativo { get; set; }

        public int Pagina { get; set; } = 1;

        public int TamanhoPagina { get; set; } = 10;
    }
}
