using System.Net.Http.Json;
using DriveNow.API.Models.Responses;

namespace DriveNow.API.Services
{
    public class ViaCepService
    {
        private readonly HttpClient _httpClient;

        public ViaCepService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ViaCepResponse?> BuscarCep(string cep)
        {
            var response = await _httpClient
                .GetFromJsonAsync<ViaCepResponse>($"https://viacep.com.br/ws/{cep}/json/");

            return response;
        }
    }
}