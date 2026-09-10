namespace ERP.Infrastructure.Security
{
    /// <summary>
    /// Ligado em appsettings na seção "Jwt". A SigningKey NUNCA deve ir commitada — usar
    /// variável de ambiente / secret manager / Azure Key Vault em produção. Precisa ter
    /// pelo menos 32 bytes (256 bits) pra HmacSha256.
    /// </summary>
    public class JwtOptions
    {
        public const string SecaoConfiguracao = "Jwt";

        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public string SigningKey { get; set; } = null!;
        public int AccessTokenMinutos { get; set; } = 15;

       
        public string AudienceSelecaoLoja { get; set; } = null!;
    }
}
