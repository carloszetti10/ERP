using ERP.Domain.DTOs.Loja;

namespace ERP.Application.Loja
{
    public interface ILojaService
    {
        Task<LojaDto> CriarLojaAsync(CriarLojaDto dto);

        Task<LojaDto?> BuscarLojaPorIdAsync(long id);

        Task<List<LojaDto>> ListarLojasAsync();

        Task<LojaDto> AtualizarLojaAsync(long id,AtualizarLojaDto dto);

        Task RemoverLojaAsync(long id);
    }
}