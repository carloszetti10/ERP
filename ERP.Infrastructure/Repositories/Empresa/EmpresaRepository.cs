using ERP.Application.Empresa;
using ERP.Domain.Model;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Repositories.Empresa
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly AppDbContext _context;

        public EmpresaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EmpresaModel> AdicionarEmpresaAsync(EmpresaModel empresa)
        {
            await _context.Empresas.AddAsync(empresa);
            return empresa;
        }

        public async Task<EmpresaModel?> ObterEmpresaPorIdAsync(long id)
        {
            return await _context.Empresas
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<EmpresaModel>> ObterTodasEmpresasAsync()
        {
            return await _context.Empresas
                .AsNoTracking()
                .ToListAsync();
        }

        public Task AtualizarEmpresaAsync(EmpresaModel empresa)
        {
            _context.Empresas.Update(empresa);

            return Task.CompletedTask;
        }

        public Task RemoverEmpresaAsync(EmpresaModel empresa)
        {
            _context.Empresas.Remove(empresa);

            return Task.CompletedTask;
        }

        public async Task<bool> ExisteEmpresaAsync(long id)
        {
            return await _context.Empresas
                .AnyAsync(x => x.Id == id);
        }

        public async Task<(List<EmpresaModel> Empresas, int TotalItens)> ObterEmpresasPaginadoAsync(string? nome, bool? ativo,int pagina,int tamanhoPagina)
        {
            var query = _context.Empresas
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                query = query.Where(x =>
                    x.Nome.ToLower().Contains(nome.ToLower()));
            }

            if (ativo.HasValue)
            {
                query = query.Where(x =>
                    x.Ativo == ativo.Value);
            }

            var totalItens = await query.CountAsync();

            var empresas = await query
                .OrderBy(x => x.Id)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina)
                .ToListAsync();
            return (empresas, totalItens);
        }
    }
}
