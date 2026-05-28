using ResenasApp.Models;
using System.Net.Http.Json;

namespace ResenasApp.Services
{
    public class ResenasService
    {
        private readonly HttpClient httpClient;

        public ResenasService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<(List<ResenaDTO> Resenas, string? Error)> ObtenerResenas()
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.GetAsync("api/Resenas");

                if (!response.IsSuccessStatusCode)
                    return ([], await ObtenerError(response));

                var resenas = await response.Content.ReadFromJsonAsync<List<ResenaDTO>>() ?? [];

                foreach (var resena in resenas)
                {
                    resena.ImagenUrl = new Uri(httpClient.BaseAddress!, $"Uploads/{resena.Id}.jpg").ToString();
                }

                return (resenas, null);
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<(List<ResenaDTO> Resenas, string? Error)> ObtenerMisResenas()
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.GetAsync("api/Resenas/misresenas");

                if (!response.IsSuccessStatusCode)
                    return ([], await ObtenerError(response));

                var resenas = await response.Content.ReadFromJsonAsync<List<ResenaDTO>>() ?? [];

                foreach (var resena in resenas)
                {
                    resena.ImagenUrl = new Uri(httpClient.BaseAddress!, $"Uploads/{resena.Id}.jpg").ToString();
                }

                return (resenas, null);
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<string?> CrearResena(CrearResenaDTO dto)
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.PostAsJsonAsync("api/Resenas", dto);

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

                return null;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<string?> EditarResena(EditarResenaDTO dto)
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.PutAsJsonAsync("api/Resenas", dto);

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

                return null;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<string?> EliminarResena(int id)
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.DeleteAsync($"api/Resenas/{id}");

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

                return null;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<string?> Like(ResenaDTO resena)
        {
            try
            {
                ValidarInternet();

                var reaccionAnterior = resena.MiReaccion;

                var response = await httpClient.PutAsync($"api/Resenas/{resena.Id}/like", null);

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

                if (reaccionAnterior == 1)
                {
                    resena.Likes = Math.Max(0, resena.Likes - 1);
                    resena.MiReaccion = 0;
                }
                else if (reaccionAnterior == 2)
                {
                    resena.Dislikes = Math.Max(0, resena.Dislikes - 1);
                    resena.Likes++;
                    resena.MiReaccion = 1;
                }
                else
                {
                    resena.Likes++;
                    resena.MiReaccion = 1;
                }

                return null;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<string?> Dislike(ResenaDTO resena)
        {
            try
            {
                ValidarInternet();

                var reaccionAnterior = resena.MiReaccion;

                var response = await httpClient.PutAsync($"api/Resenas/{resena.Id}/dislike", null);

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

                if (reaccionAnterior == 2)
                {
                    resena.Dislikes = Math.Max(0, resena.Dislikes - 1);
                    resena.MiReaccion = 0;
                }
                else if (reaccionAnterior == 1)
                {
                    resena.Likes = Math.Max(0, resena.Likes - 1);
                    resena.Dislikes++;
                    resena.MiReaccion = 2;
                }
                else
                {
                    resena.Dislikes++;
                    resena.MiReaccion = 2;
                }

                return null;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        private async Task<string> ObtenerError(HttpResponseMessage response)
        {
            var error = await response.Content.ReadAsStringAsync();

            //if (string.IsNullOrWhiteSpace(error))
            //    return "Ocurrió un error al procesar la solicitud.";

            return error;
        }

        private void ValidarInternet()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                throw new Exception("Verifica tu conexión a internet.");
        }
    }
}

