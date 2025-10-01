using ClubesAPI.Models;

namespace ClubesAPI.Data.Interfaces
{
    public interface IDirigenteRepository
    {
        Task<List<Dirigente>> GetAllAsync();
        Task<Dirigente?> GetByIdAsync(int id);
        Task<int> CreateAsync(Dirigente dirigente);
        Task<bool> UpdateAsync(int id, Dirigente dirigente);
        Task<bool> DeleteAsync(int id);
    }
}
