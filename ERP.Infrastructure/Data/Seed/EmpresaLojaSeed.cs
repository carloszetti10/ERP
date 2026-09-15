using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Model;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ERP.Infrastructure.Data.Seed
{
    // Fixtures exclusivas de Development. A senha vem de DevSeed:DemoPassword;
    // usuarios existentes nunca recebem reset, e vinculos existentes sao preservados.
    public static class EmpresaLojaSeed
    {

        public static async Task SeedAsync(AppDbContext context, UserManager<UsuarioModel> userManager,
            DevSeedOptions options, IHostEnvironment environment, ILogger logger)
        {
            // A guarda local impede fixtures em Production mesmo se o seed for chamado diretamente.
            if (!environment.IsDevelopment())
            {
                logger.LogInformation("Seed demonstrativo ignorado fora de Development.");
                return;
            }
            if (string.IsNullOrWhiteSpace(options.DemoPassword))
            {
                logger.LogInformation("Seed demonstrativo DEV nao executado: credencial nao configurada.");
                return;
            }
            var empresa = await context.Empresas.FirstOrDefaultAsync(e => e.Ativo);
            if (empresa is null)
            {
                empresa = new EmpresaModel("TESTE");
                await context.Empresas.AddAsync(empresa);
                await context.SaveChangesAsync();
                logger.LogInformation("Seed DEV: empresa criada.");
            }
            else logger.LogInformation("Seed DEV: empresa ja existente.");

            var lojaCentro = await GarantirLoja(context, empresa.Id, "Loja Centro", logger);
            var lojaFilial = await GarantirLoja(context, empresa.Id, "Loja Filial", logger);

            await GarantirFuncionarioComLojas(
                context, userManager, empresa.Id, options.DemoPassword, logger,
                usuarioNome: "funcionario1", nomeFuncionario: "Funcionário Loja Única",
                lojas: new[] { lojaCentro },
                permissoesPorLoja: new Dictionary<long, string[]>
                {
                    [lojaCentro.Id] = new[] { Permissoes.VendedorEmitirVenda }
                });

            await GarantirFuncionarioComLojas(
                context, userManager, empresa.Id, options.DemoPassword, logger,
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

        private static async Task<LojaModel> GarantirLoja(AppDbContext context, long empresaId, string nome, ILogger logger)
        {
            var loja = await context.Lojas.FirstOrDefaultAsync(l => l.EmpresaId == empresaId && l.Nome == nome);
            if (loja is not null)
            {
                logger.LogInformation("Seed DEV: loja ja existente.");
                return loja;
            }

            loja = new LojaModel(empresaId, nome, "12333");
            await context.Lojas.AddAsync(loja);
            await context.SaveChangesAsync();
            logger.LogInformation("Seed DEV: loja criada.");
            return loja;
        }

        private static async Task GarantirFuncionarioComLojas(
            AppDbContext context,
            UserManager<UsuarioModel> userManager,
            long empresaId,
            string senhaDemo,
            ILogger logger,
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

                var resultado = await userManager.CreateAsync(usuario, senhaDemo);
                if (!resultado.Succeeded)
                    throw new InvalidOperationException("Seed de usuario DEV falhou na validacao do Identity.");
            }

            // Usuario existente e reutilizado sem mudar PasswordHash ou SecurityStamp.
            logger.LogInformation("Seed DEV: usuario disponivel; credenciais existentes preservadas.");
            var funcionario = await context.Funcionarios.FirstOrDefaultAsync(f => f.UsuarioId == usuario.Id);
            if (funcionario is null)
            {
                funcionario = new FuncionarioModel(nomeFuncionario, usuario.Id, empresaId);
                await context.Funcionarios.AddAsync(funcionario);
                await context.SaveChangesAsync();
            }

            logger.LogInformation("Seed DEV: funcionario disponivel sem duplicacao.");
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

                logger.LogInformation("Seed DEV: vinculo de loja disponivel sem duplicacao.");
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
