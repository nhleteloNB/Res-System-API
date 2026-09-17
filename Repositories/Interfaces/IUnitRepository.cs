using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface IUnitRepository : IRepository<Unit>
    {
        Task<IEnumerable<Unit>> GetAllUnitsAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<Unit?> GetByIdUnitAsync(int id);
        Task<bool> IsUnitTakenAsync(string Name, int? excludedId = null);
    }
}