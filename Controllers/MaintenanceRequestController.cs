using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResAPI.DTOs;
using ResAPI.Models;
using ResAPI.Services.Interfaces;
using Microsoft.AspNetCore.RateLimiting;

namespace ResAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MaintenanceRequestController : ControllerBase
    {
        private readonly IMaintenanceRequestService _service;

        public MaintenanceRequestController(IMaintenanceRequestService service)
            => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1 || pageSize < 1)
                return BadRequest(new
                {
                    message = "Page and pageSize must be greater than 0."
                });

            var result = await _service.GetAllAsync(page, pageSize);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetById(int id)
        {
            var request = await _service.GetByIdAsync(id);

            if (request is null)
                return NotFound(new
                {
                    message = $"Maintenance request with id {id} was not found."
                });

            return Ok(request);
        }

        [AllowAnonymous]
        [EnableRateLimiting("request")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateMaintenanceRequestDTO dto)
        {
            var created = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created);
        }

        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Technician")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateMaintenanceRequestDTO dto)
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!Enum.TryParse<UserRole>(roleClaim, out var currentUserRole))
            {
                return Forbid();
            }

            int? currentUserId = null;

            if (currentUserRole == UserRole.Technician)
            {
                var userIdClaim = User.FindFirst("userId")?.Value;

                if (!int.TryParse(userIdClaim, out var technicianId))
                {
                    return Unauthorized();
                }

                currentUserId = technicianId;
            }

            try
            {
                var updated = await _service.UpdateAsync(id, dto, currentUserId, currentUserRole);

                if (updated is null)
                    return NotFound(new
                    {
                        message = $"Maintenance request with id {id} was not found."
                    });

                return Ok(updated);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("unit/{unitId:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAllForUnit(
            int unitId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1 || pageSize < 1)
                return BadRequest(new
                {
                    message = "Page and pageSize must be greater than 0."
                });

            var result = await _service.GetAllForUnitAsync(
                unitId,
                page,
                pageSize);

            return Ok(result);
        }

        [HttpGet("my-jobs")]
        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> GetMyJobs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;

            if (!int.TryParse(userIdClaim, out var technicianId))
                return Unauthorized();

            var result = await _service.GetAssignedRequestsAsync(
                technicianId,
                page,
                pageSize);

            return Ok(result);
        }
    }
}