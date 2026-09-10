using Microsoft.EntityFrameworkCore;

using ERP.Infrastructure.Data;
using ERP.Application.Auth;
using ERP.Domain.Model.Auth;

namespace ERP.Infrastructure.Repositories.Auth
{
    public class TentativaLoginRepository : ITentativaLoginRepository
    {
        private readonly AppDbContext _context;
        public TentativaLoginRepository(AppDbContext context) => _context = context;

        public async Task Registrar(TentativaLoginModel tentativa)
        {
            await _context.TentativasLogin.AddAsync(tentativa);
            await _context.SaveChangesAsync();
        }

        public async Task<int> ContarFalhasRecentes(string emailHash, TimeSpan janela, DateTime agoraUtc)
        {
            var inicioJanela = agoraUtc.Subtract(janela);

            // Conta falhas seguidas desde a última tentativa BEM-SUCEDIDA dentro da janela.
            // Assim, um login certo "reseta" o contador de bloqueio na hora.
            var ultimoSucesso = await _context.TentativasLogin
                .Where(t => t.EmailHash == emailHash && t.Sucesso && t.CriadoEm >= inicioJanela)
                .OrderByDescending(t => t.CriadoEm)
                .Select(t => (DateTime?)t.CriadoEm)
                .FirstOrDefaultAsync();

            var desde = ultimoSucesso ?? inicioJanela;

            return await _context.TentativasLogin
                .CountAsync(t => t.EmailHash == emailHash && !t.Sucesso && t.CriadoEm >= desde);
        }
    }
}
