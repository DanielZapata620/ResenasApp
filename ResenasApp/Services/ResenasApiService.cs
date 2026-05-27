using ResenasApp.Models;
using System.Net.Http.Json;

namespace ResenasApp.Services
{
    public class ResenasApiService
    {
        private readonly HttpClient httpClient;

        public ResenasApiService(HttpClient httpClient)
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

        public async Task<string?> Like(int id)
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.PutAsync($"api/Resenas/{id}/like", null);

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

                return null;
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con la API");
            }
        }

        public async Task<string?> Dislike(int id)
        {
            try
            {
                ValidarInternet();

                var response = await httpClient.PutAsync($"api/Resenas/{id}/dislike", null);

                if (!response.IsSuccessStatusCode)
                    return await ObtenerError(response);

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

            if (string.IsNullOrWhiteSpace(error))
                return "Ocurrió un error al procesar la solicitud.";

            return error;
        }

        private void ValidarInternet()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                throw new Exception("Verifica tu conexión a internet.");
        }
    }
}

//using ResenasApp.Models;
//using System.Net.Http.Json;

//namespace ResenasApp.Services
//{
//    public class ResenasApiService
//    {
//        private readonly HttpClient httpClient;

//        public ResenasApiService(HttpClient httpClient)
//        {
//            this.httpClient = httpClient;
//        }

//        public async Task<(List<ResenaDTO> Resenas, string? Error)> ObtenerResenas()
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.GetAsync("api/Resenas");

//                if (!response.IsSuccessStatusCode)
//                    return ([], await ObtenerError(response));

//                var resenas = await response.Content.ReadFromJsonAsync<List<ResenaDTO>>() ?? [];

//                foreach (var resena in resenas)
//                {
//                    resena.ImagenUrl = new Uri(httpClient.BaseAddress!, $"Uploads/{resena.Id}.jpg").ToString();
//                }

//                return (resenas, null);
//            }
//            catch (HttpRequestException)
//            {
//                return ([], "No se pudo conectar con la API");
//            }
//            catch (Exception ex)
//            {
//                return ([], ex.Message);
//            }
//        }

//        public async Task<(List<ResenaDTO> Resenas, string? Error)> ObtenerMisResenas()
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.GetAsync("api/Resenas/misresenas");

//                if (!response.IsSuccessStatusCode)
//                    return ([], await ObtenerError(response));

//                var resenas = await response.Content.ReadFromJsonAsync<List<ResenaDTO>>() ?? [];

//                foreach (var resena in resenas)
//                {
//                    resena.ImagenUrl = new Uri(httpClient.BaseAddress!, $"Uploads/{resena.Id}.jpg").ToString();
//                }
//                return (resenas, null);
//            }
//            catch (HttpRequestException)
//            {
//                return ([], "No se pudo conectar con la API");
//            }
//            catch (Exception ex)
//            {
//                return ([], ex.Message);
//            }
//        }

//        public async Task<string?> CrearResena(CrearResenaDTO dto)
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.PostAsJsonAsync("api/Resenas", dto);

//                if (!response.IsSuccessStatusCode)
//                    return await ObtenerError(response);

//                return null;
//            }
//            catch (HttpRequestException)
//            {
//                return "No se pudo conectar con la API";
//            }
//            catch (Exception ex)
//            {
//                return ex.Message;
//            }
//        }

//        public async Task<string?> EditarResena(EditarResenaDTO dto)
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.PutAsJsonAsync("api/Resenas", dto);

//                if (!response.IsSuccessStatusCode)
//                    return await ObtenerError(response);

//                return null;
//            }
//            catch (HttpRequestException)
//            {
//                return "No se pudo conectar con la API";
//            }
//            catch (Exception ex)
//            {
//                return ex.Message;
//            }
//        }

//        public async Task<string?> EliminarResena(int id)
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.DeleteAsync($"api/Resenas/{id}");

//                if (!response.IsSuccessStatusCode)
//                    return await ObtenerError(response);

//                return null;
//            }
//            catch (HttpRequestException)
//            {
//                return "No se pudo conectar con la API";
//            }
//            catch (Exception ex)
//            {
//                return ex.Message;
//            }
//        }

//        public async Task<string?> Like(int id)
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.PutAsync($"api/Resenas/{id}/like", null);

//                if (!response.IsSuccessStatusCode)
//                    return await ObtenerError(response);

//                return null;
//            }
//            catch (HttpRequestException)
//            {
//                return "No se pudo conectar con la API";
//            }
//            catch (Exception ex)
//            {
//                return ex.Message;
//            }
//        }

//        public async Task<string?> Dislike(int id)
//        {
//            try
//            {
//                ValidarInternet();

//                var response = await httpClient.PutAsync($"api/Resenas/{id}/dislike", null);

//                if (!response.IsSuccessStatusCode)
//                    return await ObtenerError(response);

//                return null;
//            }
//            catch (HttpRequestException)
//            {
//                return "No se pudo conectar con la API";
//            }
//            catch (Exception ex)
//            {
//                return ex.Message;
//            }
//        }

//        private async Task<string> ObtenerError(HttpResponseMessage response)
//        {
//            var error = await response.Content.ReadAsStringAsync();

//            if (string.IsNullOrWhiteSpace(error))
//                return "Ocurrió un error al procesar la solicitud.";

//            return error;
//        }

//        private void ValidarInternet()
//        {
//            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
//                throw new Exception("Verifica tu conexión a internet.");
//        }
//    }
//}


////using ResenasApp.Models;
////using System.Net.Http.Headers;
////using System.Net.Http.Json;

////namespace ResenasApp.Services
////{
////    public class ResenasApiService
////    {
////        private readonly HttpClient httpClient;

////        public ResenasApiService()
////        {
////            httpClient = new HttpClient
////            {
////                BaseAddress = new Uri(ApiConfig.BaseUrl)
////            };
////        }

////        public async Task<List<ResenaDTO>> ObtenerResenas()
////        {
////            AgregarToken();
////            var resenas = await httpClient.GetFromJsonAsync<List<ResenaDTO>>("api/Resenas") ?? new List<ResenaDTO>();

////            foreach (var resena in resenas)
////                resena.ImagenUrl = new Uri(httpClient.BaseAddress!, resena.Imagen.TrimStart('/')).ToString();

////            return resenas;
////        }

////        public async Task<List<ResenaDTO>> ObtenerMisResenas()
////        {
////            AgregarToken();
////            var resenas = await httpClient.GetFromJsonAsync<List<ResenaDTO>>("api/Resenas/misresenas") ?? new List<ResenaDTO>();

////            foreach (var resena in resenas)
////                resena.ImagenUrl = new Uri(httpClient.BaseAddress!, resena.Imagen.TrimStart('/')).ToString();

////            return resenas;
////        }

////        public async Task<bool> CrearResena(CrearResenaDTO dto)
////        {
////            AgregarToken();
////            var response = await httpClient.PostAsJsonAsync("api/Resenas", dto);
////            return response.IsSuccessStatusCode;
////        }

////        public async Task<bool> EditarResena(EditarResenaDTO dto)
////        {
////            AgregarToken();
////            var response = await httpClient.PutAsJsonAsync($"api/Resenas", dto);
////            return response.IsSuccessStatusCode;
////        }

////        public async Task<bool> EliminarResena(int id)
////        {
////            AgregarToken();
////            var response = await httpClient.DeleteAsync($"api/Resenas/{id}");
////            return response.IsSuccessStatusCode;
////        }

////        public async Task<bool> Like(int id)
////        {
////            AgregarToken();
////            var response = await httpClient.PutAsync($"api/Resenas/{id}/like", null);
////            return response.IsSuccessStatusCode;
////        }

////        public async Task<bool> Dislike(int id)
////        {
////            AgregarToken();
////            var response = await httpClient.PutAsync($"api/Resenas/{id}/dislike", null);
////            return response.IsSuccessStatusCode;
////        }

////        private void AgregarToken()
////        {
////            var token = Preferences.Get("token", null);
////            httpClient.DefaultRequestHeaders.Authorization = null;

////            if (!string.IsNullOrWhiteSpace(token))
////                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
////        }
////    }
////}
