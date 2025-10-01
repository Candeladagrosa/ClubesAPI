using ClubesAPI.Models;

namespace ClubesAPI.Data.Interfaces
{
    public interface ISocioRepository
    {
        Task<List<Socio>> GetAllAsync();
        Task<Socio?> GetByIdAsync(int id);
        Task<int> CreateAsync(Socio socio);
        Task<bool> UpdateAsync(int id, Socio socio);
        Task<bool> DeleteAsync(int id);
    }
}
