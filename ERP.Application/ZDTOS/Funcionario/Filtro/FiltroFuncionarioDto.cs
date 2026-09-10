

namespace ERP.Application.ZDTOS.Funcionario.Filtro
{
    public class FiltroFuncionarioDto
    {
        public int Pagina { get; set; } = 1;
        public int TamanhoPagina { get; set; } = 20;
        public string? Busca { get; set; }
    }
}
