namespace ERP.Application.ZDTOS.Auth
{
  
    public class LoginResultadoDto
    {
        public bool RequerSelecaoLoja { get; set; }

        // Preenchidos só quando RequerSelecaoLoja = true (funcionário com mais de 1 loja).
        public string? TokenSelecaoLoja { get; set; }
        public List<LojaDisponivelDto>? LojasDisponiveis { get; set; }

        // Preenchido só quando RequerSelecaoLoja = false login já finalizado sem funcionário vinculado, ou funcionário com exatamente 1 loja
        public LoginResponseDto? Login { get; set; }
    }
}
