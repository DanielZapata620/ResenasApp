using ResenasApp.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ResenasApp.Services
{
    public class ResenasApiService
    {
        private readonly HttpClient httpClient;

        public ResenasApiService()
        {
            httpClient = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl)
            };
        }

        public async Task<List<ResenaDTO>> ObtenerResenas()
        {
            AgregarToken();
            var resenas = await httpClient.GetFromJsonAsync<List<ResenaDTO>>("api/Resenas") ?? new List<ResenaDTO>();

            foreach (var resena in resenas)
                resena.ImagenUrl = new Uri(httpClient.BaseAddress!, resena.Imagen.TrimStart('/')).ToString();

            return resenas;
        }

        public async Task<List<ResenaDTO>> ObtenerMisResenas()
        {
            AgregarToken();
            var resenas = await httpClient.GetFromJsonAsync<List<ResenaDTO>>("api/Resenas/misresenas") ?? new List<ResenaDTO>();

            foreach (var resena in resenas)
                resena.ImagenUrl = new Uri(httpClient.BaseAddress!, resena.Imagen.TrimStart('/')).ToString();

            return resenas;
        }

        public async Task<bool> CrearResena(CrearResenaDTO dto)
        {
            AgregarToken();
            var response = await httpClient.PostAsJsonAsync("api/Resenas", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EditarResena(EditarResenaDTO dto)
        {
            AgregarToken();
            var response = await httpClient.PutAsJsonAsync($"api/Resenas", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarResena(int id)
        {
            AgregarToken();
            var response = await httpClient.DeleteAsync($"api/Resenas/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Like(int id)
        {
            AgregarToken();
            var response = await httpClient.PutAsync($"api/Resenas/{id}/like", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Dislike(int id)
        {
            AgregarToken();
            var response = await httpClient.PutAsync($"api/Resenas/{id}/dislike", null);
            return response.IsSuccessStatusCode;
        }

        private void AgregarToken()
        {
            var token = Preferences.Get("token", null);
            httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrWhiteSpace(token))
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
