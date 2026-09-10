namespace ERP.Application.ZDTOS.Auth
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = null!;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }

        public string UsuarioId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;

        // Preenchido só internamente pelo AuthService pro Controller setar o cookie;
        public string RefreshTokenBruto { get; set; } = null!;
        public DateTime SessaoExpiraEmUtc { get; set; }
    }
}
