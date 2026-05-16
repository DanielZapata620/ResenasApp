using ResenasApp.Models;
using System.Net.Http.Json;

namespace ResenasApp.Services
{
    public class AuthApiService
    {
        private readonly HttpClient httpClient;

        public AuthApiService()
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl)
            };
        }

        public async Task<LoginResponseDTO?> Login(LoginDTO dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/Auth", dto);

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<LoginResponseDTO>();

            if (result != null)
            {
                Preferences.Set("token", result.Token);
                Preferences.Set("nombreUsuario", result.Usuario.NombreUsuario);
                Preferences.Set("nombre", result.Usuario.Nombre);
            }

            return result;
        }

        public async Task<UsuarioDTO?> Registrar(RegistroUsuarioDTO dto)
        {
            var response = await httpClient.PostAsJsonAsync("api/Auth/registrar", dto);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<UsuarioDTO>();
        }

        public void CerrarSesion()
        {
            Preferences.Remove("token");
            Preferences.Remove("nombreUsuario");
            Preferences.Remove("nombre");
        }

        public string? ObtenerToken()
        {
            return Preferences.Get("token", null);
        }
    }
}
