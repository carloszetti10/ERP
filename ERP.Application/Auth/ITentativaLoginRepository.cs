using ERP.Domain.Model.Auth;

namespace ERP.Application.Auth
{
    public interface ITentativaLoginRepository
    {
        Task Registrar(TentativaLoginModel tentativa);

        // Quantas falhas seguidas nos últimos "janela" minutos, pra decidir bloqueio temporário.
        Task<int> ContarFalhasRecentes(string emailHash, TimeSpan janela, DateTime agoraUtc);
    }
}
