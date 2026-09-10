using ERP.Application.UnidadeTrabalho;
using ERP.Domain.Interfaces.Repositories;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Repositories.Loja
{
    public class LojaRepository : ILojaRepository
    {
        private readonly AppDbContext _context;
        public LojaRepository(AppDbContext context, IUnidadeTrabalho unidadeTrabalho)
        {
            _context = context;
        }

        public async Task<LojaModel> AdicionarLojaAsync( LojaModel loja)
        {
            await _context.Lojas.AddAsync(loja);
            return loja;
        }

        public async Task<LojaModel?> ObterLojaPorIdAsync(long idLoja)
        {
            return await _context.Lojas.FirstOrDefaultAsync(x => x.Id == idLoja);
        }

        public async Task<bool> ExisteLojaAsync(long idLoja)
        {
            return await _context.Lojas
                .AnyAsync(x => x.Id == idLoja);
        }

        public async Task<List<LojaModel>> ObterTodasLojasPorEmpresaAsync(long idEmpresa)
        {
            return await _context.Lojas.Where(x => x.EmpresaId == idEmpresa).ToListAsync();
        }

        public Task AtualizarLojaAsync(LojaModel loja)
        {
            _context.Lojas.Update(loja);
            return Task.CompletedTask;
        }

        public Task RemoverLojaAsync( LojaModel loja)
        {
            _context.Lojas.Remove(loja);
            return Task.CompletedTask;
        }

        public async Task<LojaModel?> ObterLojaGeralPorDocumentoAsync(string documento)
        {
            return await _context.Lojas.FirstOrDefaultAsync(x => x.Documento == documento);
        }
    }
}