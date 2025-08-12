using Health_Care_React_Core.Data;
using Health_Care_React_Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Health_Care_React_Core.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly HealthCareDbContext _context;

        public UserRepository(HealthCareDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .Include(p => p.Id)
                .ToListAsync();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(p => p.Id)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Users.AnyAsync(p => p.Id == id);
        }
    }

}
