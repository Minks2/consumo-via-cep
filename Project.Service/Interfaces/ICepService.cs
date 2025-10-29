using Project.Domain.Entities;

namespace Project.Service.Interfaces
{
    public interface ICepService
    {
        Task<Cep?> BuscarCepAsync(string cep);
    }
}
