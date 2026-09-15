namespace ERP.Infrastructure.Data.Seed;

// Apenas configuracao externa: nao ha senha padrao nem fallback previsivel.
// Nunca registrar esta instancia, pois suas propriedades podem conter credenciais.
public sealed class DevSeedOptions
{
    public const string SectionName = "DevSeed";
    public string? AdminUser { get; set; }
    public string? AdminEmail { get; set; }
    public string? AdminPassword { get; set; }
    public string? DemoPassword { get; set; }
}
