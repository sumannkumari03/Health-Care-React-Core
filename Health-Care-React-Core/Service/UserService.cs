using Health_Care_React_Core.Models;
using Health_Care_React_Core.Repository;

namespace Health_Care_React_Core.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddUserAsync(User user)
        {
            await _repository.AddAsync(user);
        }

        public async Task UpdateUserAsync(User user)
        {
            if (await _repository.ExistsAsync(user.Id))
            {
                await _repository.UpdateAsync(user);
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }

}
