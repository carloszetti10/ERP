namespace ERP.Application.ZDTOS.Auth
{
    public class LoginRequestDto
    {
        public string UsuarioOuEmail { get; set; } = null!;
        public string Senha { get; set; } = null!;
    }
}
