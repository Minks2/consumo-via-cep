using Project.Domain.Dto;

namespace Project.Repository.Interfaces
{
    public interface ICepRepository
    {
        Task<ViaCepResponse?> GetCepAsync(string cep);
    }
}
