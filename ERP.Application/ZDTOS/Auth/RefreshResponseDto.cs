namespace ERP.Application.ZDTOS.Auth
{
    public class RefreshResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }

        // Mesma observação do LoginResponseDto: uso interno, vira cookie, não vai no corpo da resposta.
        public string RefreshTokenBruto { get; set; } = null!;
        public DateTime SessaoExpiraEmUtc { get; set; }
    }
}
