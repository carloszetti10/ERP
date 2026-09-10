namespace ERP.Application.ZDTOS.Permissao
{
    public class PermissaoDto
    {
        public long Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Modulo { get; set; } = string.Empty;
    }
}
