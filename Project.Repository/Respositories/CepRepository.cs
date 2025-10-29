using System.Net.Http.Json;
using Project.Domain.Dto;
using Project.Repository.Interfaces;

namespace Project.Repository.Repositories
{
    public class CepRepository : ICepRepository
    {
        private readonly HttpClient _httpClient;

        public CepRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ViaCepResponse?> GetCepAsync(string cep)
        {
            var response = await _httpClient.GetFromJsonAsync<ViaCepResponse>($"https://viacep.com.br/ws/{cep}/json/");
            return response;
        }
    }
}
