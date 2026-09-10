using System.Security.Cryptography;
using System.Text;

namespace ERP.Domain.Seguranca
{
    /// <summary>
    /// Gera o token bruto (o que vai pro cookie do cliente) e calcula o hash dele
    /// (o que é salvo no banco). Nunca comparamos/guardamos o token bruto no banco —
    /// só o hash, pra que um vazamento do banco não exponha os tokens em uso.
    /// </summary>
    public static class RefreshTokenHasher
    {
        public static (string TokenBruto, string Hash) Gerar()
        {
            var bytes = RandomNumberGenerator.GetBytes(32); // 256 bits de entropia
            var tokenBruto = Convert.ToBase64String(bytes)
                .Replace("+", "-").Replace("/", "_").Replace("=", ""); // url-safe

            return (tokenBruto, CalcularHash(tokenBruto));
        }

        public static string CalcularHash(string tokenBruto)
        {
            var bytesHash = SHA256.HashData(Encoding.UTF8.GetBytes(tokenBruto));
            return Convert.ToHexString(bytesHash).ToLowerInvariant(); // 64 caracteres hex
        }
    }
}
