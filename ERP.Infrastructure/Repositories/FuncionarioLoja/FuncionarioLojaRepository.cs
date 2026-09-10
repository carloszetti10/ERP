using ERP.Application.FuncionarioLoja;
using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Enums;
using ERP.Domain.Model;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories.FuncionarioLoja
{
    public class FuncionarioLojaRepository : IFuncionarioLojaRepository
    {
        private readonly AppDbContext _context;
        public FuncionarioLojaRepository(AppDbContext context) => _context = context;

        public async Task<List<LojaModel>> ListarLojasAtivasDoFuncionario(long funcionarioId)
        {
            return await _context.FuncionarioLojas
                .Where(fl => fl.FuncionarioId == funcionarioId && fl.Ativo && fl.Loja.Ativo)
                .Select(fl => fl.Loja)
                .ToListAsync();
        }

        public async Task<FuncionarioLojaModel?> BuscarVinculoAtivo(long funcionarioId, long lojaId, long empresaId)
        {
            return await _context.FuncionarioLojas
                .Include(fl => fl.Loja)
                .Include(fl => fl.Funcionario)
                .Include(fl => fl.Empresa)
                .FirstOrDefaultAsync(fl =>
                    fl.FuncionarioId == funcionarioId &&
                    fl.LojaId == lojaId &&
                    fl.EmpresaId == empresaId &&
                    fl.Ativo &&
                    fl.Loja.Ativo);
        }

        public async Task<List<FuncionarioLojaModel>> ListarTodosVinculosPorEmpresaAsync(long empresaId)
        {
            return await _context.FuncionarioLojas
                .AsNoTracking()
                .Include(x => x.Funcionario)
                .Include(x => x.Loja)
                .Include(x => x.Empresa)
                .Where(x => x.EmpresaId == empresaId)
                .ToListAsync();
        }

        public async Task<FuncionarioLojaModel?> BuscarVinculoPorId(long funcionarioLojaId)
        {
            return await _context.FuncionarioLojas
                .Include(x => x.Funcionario)
                .Include(x => x.Loja)
                .FirstOrDefaultAsync(x =>
                    x.Id == funcionarioLojaId &&
                    x.Ativo);
        }

        public async Task<FuncionarioLojaModel> AdicionarVinculoFuncionarioLojaAsync(FuncionarioLojaModel vinculo)
        {
            await _context.FuncionarioLojas.AddAsync(vinculo);
            return vinculo;
        }


        public async Task AdicionarPermissaoPorTipoUser(TipoUsuario tipo, FuncionarioLojaModel vinculo)
        {
            if (vinculo == null)
                throw new ArgumentNullException(nameof(vinculo));

            var permissoes = MapeamentoPermissoes.ObterPermissoes(tipo);

            foreach (var permissao in permissoes)
            {
                var existe = await _context.FuncionarioLojaClaims
                    .AnyAsync(c =>
                        c.FuncionarioLojaId == vinculo.Id &&
                        c.Tipo == "Permissao" &&
                        c.Valor == permissao);

                if (!existe)
                {
                    var claim = new FuncionarioLojaClaimModel(vinculo.Id, "Permissao", permissao);
                    await _context.FuncionarioLojaClaims.AddAsync(claim);
                }
            }

            //await _context.SaveChangesAsync();
        }

        public async Task<List<string>> BuscarPermissoes(long funcionarioLojaId)
        {
            return await _context.FuncionarioLojaClaims
                .Where(c => c.FuncionarioLojaId == funcionarioLojaId && c.Tipo == "Permissao")
                .Select(c => c.Valor)
                .ToListAsync();
        }

        public async Task SincronizarPermissoes(long funcionarioLojaId, List<string> nomesPermissoes)
        {
            var claimsAtuais = await _context.FuncionarioLojaClaims
                .Where(c => c.FuncionarioLojaId == funcionarioLojaId && c.Tipo == "Permissao")
                .ToListAsync();

            if (claimsAtuais.Count > 0)
                _context.FuncionarioLojaClaims.RemoveRange(claimsAtuais);

            var novasClaims = nomesPermissoes
                .Select(nome => new FuncionarioLojaClaimModel(funcionarioLojaId, nome))
                .ToList();

            if (novasClaims.Count > 0)
                await _context.FuncionarioLojaClaims.AddRangeAsync(novasClaims);

            await _context.SaveChangesAsync();
        }
    }
}
