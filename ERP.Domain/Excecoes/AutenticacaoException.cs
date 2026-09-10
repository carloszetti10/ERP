namespace ERP.Domain.Excecoes
{

    public sealed class AutenticacaoException : Exception
    {
        public string Codigo { get; }
        public int StatusCode { get; }

        private AutenticacaoException(string codigo, string mensagem, int statusCode) : base(mensagem)
        {
            Codigo = codigo;
            StatusCode = statusCode;
        }

        public static AutenticacaoException CredenciaisInvalidas() =>
            new("CREDENCIAIS_INVALIDAS", "Usuário ou senha inválidos.", 401);

        public static AutenticacaoException UsuarioInativo() =>
            new("USUARIO_INATIVO", "Este usuário está inativo.", 401);

        public static AutenticacaoException BloqueadoTemporariamente(int minutos) =>
            new("LOGIN_BLOQUEADO_TEMPORARIAMENTE", $"Muitas tentativas. Tente novamente em {minutos} minuto(s).", 429);

        public static AutenticacaoException RefreshTokenInvalido() =>
            new("REFRESH_TOKEN_INVALIDO", "Sessão inválida, faça login novamente.", 401);

        public static AutenticacaoException RefreshTokenExpirado() =>
            new("REFRESH_TOKEN_EXPIRADO", "Sessão expirada, faça login novamente.", 401);

        public static AutenticacaoException ReusoDetectado() =>
            new("REFRESH_TOKEN_REUTILIZADO", "Atividade suspeita detectada, todas as sessões foram encerradas por segurança.", 401);

        public static AutenticacaoException SessaoInvalida() =>
            new("SESSAO_INVALIDA", "Sessão inválida ou encerrada.", 401);

        public static AutenticacaoException SessaoNaoEncontrada() =>
            new("SESSAO_NAO_ENCONTRADA", "Sessão não encontrada.", 404);

        // exceções do fluxo de multiempresa/multiloja.
        public static AutenticacaoException FuncionarioSemLoja() =>
            new("FUNCIONARIO_SEM_LOJA", "Funcionário não possui nenhuma loja vinculada.", 403);

        public static AutenticacaoException LojaInvalida() =>
            new("LOJA_INVALIDA", "Você não possui acesso a esta loja ou ela está inativa.", 403);

        public static AutenticacaoException TokenSelecaoLojaInvalido() =>
            new("TOKEN_SELECAO_LOJA_INVALIDO", "Token de seleção de loja inválido ou expirado.", 401);

        public static AutenticacaoException SessaoSemContextoLoja() =>
            new("SESSAO_SEM_CONTEXTO_LOJA", "Esta sessão não possui contexto de loja para trocar.", 400);
    }
}
