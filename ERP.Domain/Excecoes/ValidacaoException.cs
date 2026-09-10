namespace ERP.Domain.Excecoes
{
    public class ValidacaoException : Exception
    {
        public ValidacaoException(string mensagem)
            : base(mensagem)
        {
            //exemplo
            //throw new ValidacaoException("O CPF é obrigatório.");
        }
    }
}
