namespace ResenasApp.Models
{
    public class LoginDTO
    {
        public string? Usuario { get; set; }
        public string? Contrasena { get; set; }
    }

    public class LoginResponseDTO
    {
        public string Token { get; set; } = null!;
        public UsuarioDTO Usuario { get; set; } = null!;
    }
}
