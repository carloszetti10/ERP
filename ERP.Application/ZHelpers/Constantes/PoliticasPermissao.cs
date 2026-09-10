

using Microsoft.AspNetCore.Authorization;

namespace ERP.Application.ZHelpers.Constantes
{
    public static class PoliticasPermissao
    {
        // esse metodo e para ser chamado na program 
        //como vai ser muita permissao criei ele aqui
        public static void AdicionarPoliticas(AuthorizationOptions options)
        {

            // adm
     
            // vendedor
            options.AddPolicy(Permissoes.VendedorEmitirVenda,
                policy => policy.RequireClaim("Permissao", Permissoes.VendedorEmitirVenda));

        }
    }
}
