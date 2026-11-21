using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;

namespace ResAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingController : ControllerBase
    {
        private readonly ITrackingService _service;

        public TrackingController(ITrackingService service) => _service = service;

        // POST so the access code never ends up in a URL or a server log.
        [HttpPost]
        [AllowAnonymous]
        [EnableRateLimiting("track")]
        public async Task<IActionResult> Track([FromBody] TrackRequestDTO dto)
        {
            var result = await _service.TrackAsync(dto.UnitId, dto.AccessCode);

            if (result is null)
                return Unauthorized(new { message = "The unit or access code is incorrect." });

            return Ok(result);
        }
    }
}