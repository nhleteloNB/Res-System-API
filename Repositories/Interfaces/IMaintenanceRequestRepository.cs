using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface IMaintenanceRequestRepository : IRepository<MaintenanceRequest>
    {
        Task<IEnumerable<MaintenanceRequest>> GetAllRequestsAsync(int page, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<MaintenanceRequest?> GetByIdRequestAsync(int id);
        Task<IEnumerable<MaintenanceRequest>> GetAllRequestsForUnitAsync(int unitId, int page, int pageSize);
        Task<int> GetTotalCountForUnitAsync(int unitId);
        Task<IEnumerable<MaintenanceRequest>> GetAssignedRequestsAsync(int technicianId, int page, int pageSize);
        Task<int> GetAssignedRequestsCountAsync(int technicianId);
    }
}