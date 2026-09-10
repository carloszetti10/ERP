

using ERP.Application.ZDTOS.Funcionario;

namespace ERP.Application.ZDTOS.Funcionario.Filtro
{
    public class ResultadoPaginadoFuncionarioDto
    {
        public List<FuncionarioDto> Itens { get; set; } = new();
        public int TotalRegistros { get; set; }
        public int Pagina { get; set; }
        public int TamanhoPagina { get; set; }
    }
}
