using ERP.Domain.Model.Auth;

namespace ERP.Application.Auth
{
    public interface IEventoSegurancaRepository
    {
        Task Registrar(EventoSegurancaModel evento);
    }
}
