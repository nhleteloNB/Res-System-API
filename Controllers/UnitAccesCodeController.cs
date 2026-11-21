using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResAPI.Services.Interfaces;

namespace ResAPI.Controllers
{
    // Kept separate from UnitController so unit permissions stay as they are.
    [ApiController]
    [Route("api/unit")]
    [Authorize(Roles = "Admin,Manager")]
    public class UnitAccessCodeController : ControllerBase
    {
        private readonly IUnitService _service;

        public UnitAccessCodeController(IUnitService service) => _service = service;

        // Shows the unit's current code. Safe to call any number of times, it
        // never changes the code.
        [HttpGet("{id:int}/access-code")]
        public async Task<IActionResult> Get(int id)
        {
            var unit = await _service.GetAccessCodeAsync(id);

            if (unit is null)
                return NotFound(new { message = $"Unit with id {id} was not found." });

            return Ok(unit);
        }

        [HttpPost("{id:int}/access-code")]
        public async Task<IActionResult> Reset(int id)
        {
            var unit = await _service.ResetAccessCodeAsync(id);

            if (unit is null)
                return NotFound(new { message = $"Unit with id {id} was not found." });

            return Ok(unit);
        }
    }
}