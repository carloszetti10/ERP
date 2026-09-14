using ERP.Application.Funcionario;
using ERP.Application.ZDTOS.Funcionario.Filtro;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace ERP.Infrastructure.Repositories.Funcionario
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly AppDbContext _context;
        public FuncionarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FuncionarioModel> Adicionar(FuncionarioModel tecnico)
        {
            await _context.Funcionarios.AddAsync(tecnico);
            return tecnico;
        }

        public async Task<FuncionarioModel?> BuscarPorId(long id, long idEmpresa)
        {
            return await _context.Funcionarios
                .Include(x => x.Usuario)
                .Include(x => x.FuncionarioLojas)
                .FirstOrDefaultAsync(x => x.Id == id && x.EmpresaId == idEmpresa);
        }

        public async Task<FuncionarioModel?> BuscarPorUsuarioId(string usuarioId)
        {
            return await _context.Funcionarios
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId);
        }

        public async Task<List<FuncionarioModel>> ListarFuncionarioEmpresa(long idEmpresa)
        {
            return await _context.Funcionarios
                .Where(x => x.EmpresaId == idEmpresa)
                .Include(x => x.Usuario)
                .Include(x => x.FuncionarioLojas)
                .ToListAsync();
        }

        public Task Atualizar(FuncionarioModel tecnico)
        {
            _context.Funcionarios.Update(tecnico);
            return Task.CompletedTask;
        }

        public  Task Remover(FuncionarioModel tecnico)
        {
            _context.Funcionarios.Remove(tecnico);
            return Task.CompletedTask;
        }

        public async Task<(List<FuncionarioModel> item, int total)> ListarPaginado(FiltroFuncionarioDto filtro, long idEmpresa)
        {
            var query = _context.Funcionarios.AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(filtro.Busca))
            {
                var termo = filtro.Busca.Trim().ToLower();
                query = query.Where(c =>
                    c.Nome.ToLower().Contains(termo));
            }

            query = query.Where(c => c.EmpresaId == idEmpresa);
            //query = query.Where(c => c.Usuario.Ativo);

            query = query.OrderBy(c => c.Id);

            var total = await query.CountAsync();

            var itens = await query
                .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
                .Take(filtro.TamanhoPagina)
                .ToListAsync();

            return (itens, total);
        }
    }
}