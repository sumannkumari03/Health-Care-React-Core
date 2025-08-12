using Health_Care_React_Core.Models;

namespace Health_Care_React_Core.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> GetByIdAsync(int id);
        Task AddAsync(User patient);
        Task UpdateAsync(User patient);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }

}
