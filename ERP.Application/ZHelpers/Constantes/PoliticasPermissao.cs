

using Microsoft.AspNetCore.Authorization;

namespace ERP.Application.ZHelpers.Constantes
{
    public static class PoliticasPermissao
    {
        // esse metodo e para ser chamado na program 
        //como vai ser muita permissao criei ele aqui
        public static void AdicionarPoliticas(AuthorizationOptions options)
        {

            // Adm Empresa
            options.AddPolicy(Permissoes.FuncionarioCriar,
               policy => policy.RequireClaim("Permissao", Permissoes.FuncionarioCriar));

            options.AddPolicy(Permissoes.FuncionarioVisualizar,
               policy => policy.RequireClaim("Permissao", Permissoes.FuncionarioVisualizar));

            options.AddPolicy(Permissoes.FuncionarioAtualizar,
              policy => policy.RequireClaim("Permissao", Permissoes.FuncionarioAtualizar));

            options.AddPolicy(Permissoes.FuncionarioExcluir,
              policy => policy.RequireClaim("Permissao", Permissoes.FuncionarioCriar));

            // vendedor
            options.AddPolicy(Permissoes.VendedorEmitirVenda,
                policy => policy.RequireClaim("Permissao", Permissoes.VendedorEmitirVenda));

        }
    }
}
