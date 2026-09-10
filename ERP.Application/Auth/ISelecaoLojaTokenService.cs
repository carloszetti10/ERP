namespace ERP.Application.Auth
{

    public interface ISelecaoLojaTokenService
    {
        string GerarToken(string usuarioId, long funcionarioId, long empresaId);

        (string UsuarioId, long FuncionarioId, long EmpresaId)? ValidarToken(string tokenBruto);
    }
}
