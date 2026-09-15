using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Model;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Data.Seed
{
    /// <summary>
    /// Dados de exemplo só pra testar o fluxo de multiempresa/multiloja localmente. Cria:
    /// - 1 Empresa com 2 Lojas ("Loja Centro" e "Loja Filial")
    /// - "funcionario1" vinculado só à Loja Centro -> login resolve a loja sozinho (1 loja)
    /// - "funcionario2" vinculado às duas lojas -> login pede seleção de loja (POST /auth/selecionar-loja)
    /// Idempotente: roda toda vez que a API sobe, mas só cria o que ainda não existe.
    /// Senha dos dois: "Demo123" (atende a política configurada no Program.cs).
    /// </summary>
    public static class EmpresaLojaSeed
    {
        private const string SenhaDemo = "Demo123";

        public static async Task SeedAsync(AppDbContext context, UserManager<UsuarioModel> userManager)
        {
            var empresa = await context.Empresas.FirstOrDefaultAsync(e => e.Ativo);
            if (empresa is null)
            {
                empresa = new EmpresaModel("TESTE");
                await context.Empresas.AddAsync(empresa);
                await context.SaveChangesAsync();
            }

            var lojaCentro = await GarantirLoja(context, empresa.Id, "Loja Centro");
            var lojaFilial = await GarantirLoja(context, empresa.Id, "Loja Filial");

            await GarantirFuncionarioComLojas(
                context, userManager, empresa.Id,
                usuarioNome: "funcionario1", nomeFuncionario: "Funcionário Loja Única",
                lojas: new[] { lojaCentro },
                permissoesPorLoja: new Dictionary<long, string[]>
                {
                    [lojaCentro.Id] = new[] { Permissoes.VendedorEmitirVenda }
                });

            await GarantirFuncionarioComLojas(
                context, userManager, empresa.Id,
                usuarioNome: "funcionario2", nomeFuncionario: "Funcionário Multi-Loja",
                lojas: new[] { lojaCentro, lojaFilial },
                // Permissão diferente por loja, de propósito, pra deixar visível no Access
                // Token que o mesmo funcionário pode ter permissões distintas em cada loja
                // (item 6 do roteiro) assim que ele selecionar uma ou trocar de loja.
                permissoesPorLoja: new Dictionary<long, string[]>
                {
                    [lojaCentro.Id] = new[] { Permissoes.VendedorEmitirVenda },
                    [lojaFilial.Id] = Array.Empty<string>()
                });
        }

        private static async Task<LojaModel> GarantirLoja(AppDbContext context, long empresaId, string nome)
        {
            var loja = await context.Lojas.FirstOrDefaultAsync(l => l.EmpresaId == empresaId && l.Nome == nome);
            if (loja is not null) return loja;

            loja = new LojaModel(empresaId, nome, "12333");
            await context.Lojas.AddAsync(loja);
            await context.SaveChangesAsync();
            return loja;
        }

        private static async Task GarantirFuncionarioComLojas(
            AppDbContext context,
            UserManager<UsuarioModel> userManager,
            long empresaId,
            string usuarioNome,
            string nomeFuncionario,
            LojaModel[] lojas,
            Dictionary<long, string[]> permissoesPorLoja)
        {
            var usuario = await userManager.FindByNameAsync(usuarioNome);
            if (usuario is null)
            {
                usuario = new UsuarioModel
                {
                    UserName = usuarioNome,
                    Email = $"{usuarioNome}@sistema.local",
                    EmailConfirmed = true,
                    Ativo = true
                };

                var resultado = await userManager.CreateAsync(usuario, SenhaDemo);
                if (!resultado.Succeeded)
                    throw new Exception(string.Join(", ", resultado.Errors.Select(e => e.Description)));
            }

            var funcionario = await context.Funcionarios.FirstOrDefaultAsync(f => f.UsuarioId == usuario.Id);
            if (funcionario is null)
            {
                funcionario = new FuncionarioModel(nomeFuncionario, usuario.Id, empresaId);
                await context.Funcionarios.AddAsync(funcionario);
                await context.SaveChangesAsync();
            }

            foreach (var loja in lojas)
            {
                var vinculo = await context.FuncionarioLojas
                    .FirstOrDefaultAsync(fl => fl.FuncionarioId == funcionario.Id && fl.LojaId == loja.Id);

                if (vinculo is null)
                {
                    vinculo = new FuncionarioLojaModel(funcionario.Id, loja.Id, empresaId);
                    await context.FuncionarioLojas.AddAsync(vinculo);
                    await context.SaveChangesAsync();
                }

                if (permissoesPorLoja.TryGetValue(loja.Id, out var permissoes) && permissoes.Length > 0)
                {
                    var jaTem = await context.FuncionarioLojaClaims
                        .AnyAsync(c => c.FuncionarioLojaId == vinculo.Id);

                    if (!jaTem)
                    {
                        var claims = permissoes.Select(p => new FuncionarioLojaClaimModel(vinculo.Id, p));
                        await context.FuncionarioLojaClaims.AddRangeAsync(claims);
                        await context.SaveChangesAsync();
                    }
                }
            }
        }
    }
}
