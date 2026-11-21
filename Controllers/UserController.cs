using ResAPI.DTOs;
using ResAPI.Models;
using ResAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ResAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService) => _userService = userService;

        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _userService.GetAllAsync(
                page,
                pageSize,
                role);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return user is null ? NotFound() : Ok(user);
        }


        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateUserDTO dto)
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!Enum.TryParse<UserRole>(roleClaim, out var currentUserRole))
            {
                return Forbid();
            }

            var updated = await _userService.UpdateAsync(id, dto, currentUserRole);

            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpGet("me")]
        [Authorize(Roles = "Technician,Washer")]
        public async Task<IActionResult> GetMe()
        {
            if (!int.TryParse(User.FindFirst("userId")?.Value, out var userId))
                return Unauthorized();

            var user = await _userService.GetByIdAsync(userId);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPatch("me/availability")]
        [Authorize(Roles = "Technician,Washer")]
        public async Task<IActionResult> SetMyAvailability([FromBody] SetAvailabilityDTO dto)
        {
            if (!int.TryParse(User.FindFirst("userId")?.Value, out var userId))
                return Unauthorized();

            if (!dto.IsAvailable.HasValue)
                return BadRequest(new { message = "isAvailable is required." });

            var updated = await _userService.SetAvailabilityAsync(userId, dto.IsAvailable.Value);
            return updated is null ? NotFound() : Ok(updated);
        }

    }
}