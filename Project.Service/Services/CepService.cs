using Project.Domain.Entities;
using Project.Repository.Interfaces;
using Project.Service.Interfaces;

namespace Project.Service.Services
{
    public class CepService : ICepService
    {
        private readonly ICepRepository _cepRepository;

        public CepService(ICepRepository cepRepository)
        {
            _cepRepository = cepRepository;
        }

        public async Task<Cep?> BuscarCepAsync(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return null;

            var viaCep = await _cepRepository.GetCepAsync(cep);

            if (viaCep == null || viaCep.Cep == null)
                return null;

            return new Cep
            {
                Codigo = viaCep.Cep,
                Logradouro = viaCep.Logradouro ?? "",
                Bairro = viaCep.Bairro ?? "",
                Localidade = viaCep.Localidade ?? "",
                Uf = viaCep.Uf ?? ""
            };
        }
    }
}
