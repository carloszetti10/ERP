using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace OS.Infrastructure.Data.Seed
{
    public static class PermissaoSeed
    {
        public static async Task SeedPermissoesAsync(AppDbContext context)
        {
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

            var nomesExistentes = await context.Permissoes
                .Select(p => p.Nome)
                .ToListAsync();

            var permissoesNovas = permissoes
                .Where(p => !nomesExistentes.Contains(p.Nome))
                .ToList();

            if (permissoesNovas.Any())
            {
                await context.Permissoes.AddRangeAsync(permissoesNovas);
                await context.SaveChangesAsync();
            }
        }
    }
}