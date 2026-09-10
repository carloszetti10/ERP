

using ERP.Application.ZDTOS.Usuario;
using ERP.Domain.Model;

namespace ERP.Application.Usuario
{
    public static class UsuarioMapper
    {
        //public static AuthDto ParaDto(UsuarioModel model, string token)
        //{
        //    return new AuthDto
        //    {
        //        Id = model.Id,
        //        Usuario = model.UserName!,
        //        Email = model.Email!,
        //        Token = token 
        //    };
        //}

        public static UsuarioDto ParaUsuarioDto(UsuarioModel model)
        {
            return new UsuarioDto
            {
                Id = model.Id,
                UserName = model.UserName!,
                Email = model.Email!,
                Ativo = model.Ativo,
                DataCadastro = model.DataCadastro,
                IdFuncionario = model.Funcionario?.Id,
                NomeFuncionario = model.Funcionario?.Nome
            };
        }

        public static void AtualizarModel(UsuarioModel model, AtualizarUsuarioDto dto)
        {
            model.UserName = dto.UserName;
            model.Email = dto.Email;
            model.Ativo = dto.Ativo;
        }
    }
}
