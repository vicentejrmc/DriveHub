namespace DriveHub.Api.DTOs.Auth
{
    /// <summary>
    /// DTO de resposta de autenticação.
    /// NUNCA devolva a entidade "Usuario" inteira aqui por questões de segurança.
    /// Devolvemos apenas o que o Frontend precisa para funcionar.
    /// </summary>

    public class AuthResponseDto
    {
        //Token JWT que o Frontend deve armazenar e enviar em cada requisição subsequente.
        public string Token { get; set; }

        // Dado útil para a interface exibir, ex: "Bem-vindo, João!"
        public string NomeUsuario { get; set; }

        //Para o front-end saber o que exibir de acord com o perfil do usuário, 
        //ex: "Administrador", "Usuário Comum", etc.
        public string Perfil { get; set; }
        public bool PrimeiroAcesso { get; set; }
    }
}
