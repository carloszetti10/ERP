using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace OS.Infrastructure.Data.Seed
{
    public static class PermissaoSeed
    {
        public static async Task SeedPermissoesAsync(AppDbContext context, ILogger logger)
        {
            // Metadados estruturais idempotentes; nao criam contas nem dados demonstrativos.
            var permissoes = new List<PermissaoModel>
            {
                // Vendedor
                new PermissaoModel
                {
                    Nome = Permissoes.VendedorEmitirVenda,
                    Descricao = "Permite Emitir vendas.",
                    Modulo = "Vendedor"
                },

                // Funcionario
                new PermissaoModel
                {
                    Nome = Permissoes.FuncionarioCriar,
                    Descricao = "Permite Criar Funcionarios",
                    Modulo = "Funcionario"
                }

            };  

            var nomesExistentes = await context.Permissoes.AsNoTracking()
                .Select(p => p.Nome)
                .ToListAsync();

            var permissoesNovas = permissoes
                .Where(p => !nomesExistentes.Contains(p.Nome))
                .ToList();

            if (permissoesNovas.Any())
            {
                await context.Permissoes.AddRangeAsync(permissoesNovas);
                await context.SaveChangesAsync();
                logger.LogInformation("Seed estrutural de permissoes executado: {Count} criadas.", permissoesNovas.Count);
            }
            else logger.LogInformation("Seed estrutural de permissoes ignorado: entidades ja existentes.");
        }
    }
}