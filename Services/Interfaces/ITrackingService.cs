using ResAPI.DTOs;

namespace ResAPI.Services.Interfaces
{
    public interface ITrackingService
    {
        Task<TrackingResultDTO?> TrackAsync(int unitId, string accessCode);
    }
}