namespace ERP.Application.ZDTOS.Auth
{
    public class SessaoDto
    {
        public Guid Id { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime UltimoUsoEm { get; set; }
        public DateTime ExpiraEm { get; set; }
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }

        // Marca se é a sessão da requisição atual, pro front destacar "este dispositivo".
        public bool Atual { get; set; }
    }
}
