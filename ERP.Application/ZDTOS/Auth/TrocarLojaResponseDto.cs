namespace ERP.Application.ZDTOS.Auth
{
    public class TrocarLojaResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }
    }
}
