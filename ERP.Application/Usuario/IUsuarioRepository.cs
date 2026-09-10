
using ERP.Domain.Enums;
using ERP.Domain.Model;
using System.Security.Claims;
namespace ERP.Application.Usuario
{
    public interface IUsuarioRepository
    {
        Task<UsuarioModel> Criar(UsuarioModel usuario, string senha);

        Task<UsuarioModel?> BuscarPorId(string id);

        Task<List<UsuarioModel>> Listar();

        Task Atualizar(UsuarioModel usuario);

        Task Remover(UsuarioModel usuario);

        Task<UsuarioModel> BuscarPeloUserEmail(string usuario);
        Task<UsuarioModel> BuscarPeloEmail(string usuario);
        Task<UsuarioModel> BuscarPeloUserName(string usuario);
        Task<Boolean> ValidarSenha(UsuarioModel usuario, string senha);
     
    }
}
