using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface ILaundryRequestRepository : IRepository<LaundryRequest>
    {
        Task<IEnumerable<LaundryRequest>> GetAllRequestsAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<LaundryRequest?> GetByIdRequestAsync(int id);
        Task<IEnumerable<LaundryRequest>> GetAllRequestsForUnitAsync(int unitId, int page, int pageSize);
        Task<int> GetTotalCountForUnitAsync(int unitId);
        Task<IEnumerable<LaundryRequest>> GetAssignedRequestsAsync(int washerId, int page, int pageSize);
        Task<int> GetAssignedRequestsCountAsync(int washerId);
    }
}