namespace ERP.Application.Auth
{

    public class AuthOptions
    {
        public const string SecaoConfiguracao = "Auth";

        public int AccessTokenMinutos { get; set; } = 15;
        public int SessaoDias { get; set; } = 30;
        public int RefreshTokenDias { get; set; } = 30;
        public int SelecaoLojaMinutos { get; set; } = 5;

        public int LoginFalhasLimite { get; set; } = 5;
        public int LoginJanelaMinutos { get; set; } = 15;
        public int LoginBloqueioMinutos { get; set; } = 15;

        public string RefreshCookieNome { get; set; } = "os_refresh";
    }
}
