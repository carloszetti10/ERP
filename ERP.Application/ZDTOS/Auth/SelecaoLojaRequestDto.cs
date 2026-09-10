namespace ERP.Application.ZDTOS.Auth
{
    // Mesmo formato serve tanto pra POST /auth/selecionar-loja quanto pra POST /auth/trocar-loja.
    public class SelecaoLojaRequestDto
    {
        public long LojaId { get; set; }
    }
}
