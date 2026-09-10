using ERP.Application.Permissao;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace ERP.Infrastructure.Repositories.Permissao
{
    public class PermissaoRepository : IPermissaoRepository
    {
        private readonly AppDbContext _context;

        public PermissaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PermissaoModel?> BuscarPorId(long id)
        {
            return await _context.Permissoes
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<PermissaoModel?> BuscarPorNome(string nome)
        {
            return await _context.Permissoes
                .FirstOrDefaultAsync(x => x.Nome == nome);
        }

        public async Task<List<PermissaoModel>> Listar()
        {
            return await _context.Permissoes
                .ToListAsync();
        }
    }
}
