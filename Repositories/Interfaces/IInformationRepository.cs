using ResAPI.Models;

namespace ResAPI.Repositories.Interfaces
{
    public interface IInformationRepository : IRepository<Information>
    {
        Task<IEnumerable<Information>> GetAllInformationsAsync(InformationSection? section, int page, int pageSize);
        Task<int> GetTotalCountAsync(InformationSection? section);
        Task<Information?> GetByIdInformationAsync(int id);
    }
}