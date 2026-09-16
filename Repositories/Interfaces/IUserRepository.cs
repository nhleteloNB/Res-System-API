using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<IEnumerable<User>> GetAllUsersAsync(int page, int pageSize, UserRole currentUserRole);
        Task<User?> GetByIdUserAsync(int id);
        Task<int> GetTotalCountAsync();
        Task<bool> IsUserNameTakenAsync(string userName, int? excludedId = null);
        Task<bool> IsPhoneNumberTakenAsync(string phoneNumber, int? excludedId = null);
    }
}