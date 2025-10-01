using ClubesAPI.Models;

namespace ClubesAPI.Data.Interfaces
{
    public interface IClubRepository
    {
        Task<List<Club>> GetAllAsync();
        Task<Club?> GetByIdAsync(int id);
        Task<int> CreateAsync(Club club);
        Task<bool> UpdateAsync(int id, Club club);
        Task<bool> DeleteAsync(int id);
    }
}
