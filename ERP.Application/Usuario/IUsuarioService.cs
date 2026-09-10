
using ERP.Application.ZDTOS.Permissao;
using ERP.Application.ZDTOS.Usuario;
using ERP.Domain.Enums;
using ERP.Domain.Model;


namespace ERP.Application.Usuario
{
    public interface IUsuarioService
    {
       
        Task<UsuarioModel> Criar(UsuarioModel usuario, string senha);

        Task<UsuarioDto> BuscarPorId(string id);

        Task<List<UsuarioDto>> Listar();

        Task<UsuarioDto> Atualizar(string id, AtualizarUsuarioDto dto);

        Task Remover(string id);

        //Task<List<PermissaoDto>> ListarPermissoes(string id);
        //Task<List<PermissaoDto>> AtualizarPermissoes(string id, List<long> idsPermissao);
    }
}