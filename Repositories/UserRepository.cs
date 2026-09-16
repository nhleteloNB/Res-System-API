using ResAPI.Data;
using ResAPI.Models;
using ResAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ResAPI.Repositories
{
    public class UserRepository : Repository<User> ,IUserRepository
    {
        public UserRepository(AppDbContext db) : base(db) {}

        public async Task<IEnumerable<User>> GetAllUsersAsync(
            int page,
            int pageSize,
            UserRole currentUserRole)
        {
            var query = _db.Users.AsQueryable();

            if (currentUserRole == UserRole.Manager)
            {
                query = query.Where(u => u.Role != UserRole.Admin);
            }

            return await query
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync() =>
            await _db.Users.CountAsync();

        public async Task<User?> GetByIdUserAsync(int id) =>
            await _db.Users
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> IsPhoneNumberTakenAsync(string phoneNumber, int? excludeId = null)
        {
            var query = _db.Users.Where(b => b.PhoneNumber == phoneNumber);

            if(excludeId.HasValue)
                query = query.Where(b => b.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<bool> IsUserNameTakenAsync(string userName, int? excludeId = null)
        {
            var query = _db.Users.Where(b => b.Username == userName);

            if(excludeId.HasValue)
                query = query.Where(b => b.Id != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}