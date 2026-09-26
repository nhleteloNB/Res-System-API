using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface ILaundrySlotRepository : IRepository<LaundrySlot>
    {
        Task<IEnumerable<LaundrySlot>> GetAllSlotsAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<LaundrySlot?> GetByIdSlotAsync(int id);
        Task<bool> IsSlotTakenAsync(int washerNumber, int? excludeId = null);
    }
}