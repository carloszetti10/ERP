using ERP.Domain.Enums;


namespace ERP.Application.ZHelpers.Constantes
{
    public static class MapeamentoPermissoes
    {
        //esse metodo mapea as pemissao para ser chamado no repository e gravar as permissao por tipo de user
        public static List<string> ObterPermissoes(TipoUsuario tipo)
        {
            return tipo switch
            {
            TipoUsuario.Administrador => new()
            { 
            },

            TipoUsuario.AdmLoja => new()
            {
                Permissoes.AdmLojaListarTodasLojas,
                Permissoes.FuncionarioCriar,
                Permissoes.FuncionarioVisualizar,
                Permissoes.FuncionarioAtualizar,
                Permissoes.FuncionarioExcluir
            },

            TipoUsuario.Vendedor => new()
            {
                Permissoes.VendedorEmitirVenda,
            },
                _ => new()
            };
        }
    }
}