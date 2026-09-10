
using ERP.Application.Auth;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Data;

namespace ERP.Infrastructure.Repositories.Auth
{
    public class EventoSegurancaRepository : IEventoSegurancaRepository
    {
        private readonly AppDbContext _context;
        public EventoSegurancaRepository(AppDbContext context) => _context = context;

        public async Task Registrar(EventoSegurancaModel evento)
        {
            await _context.EventosSeguranca.AddAsync(evento);
            await _context.SaveChangesAsync();
        }
    }
}
