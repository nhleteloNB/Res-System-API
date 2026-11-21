using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResAPI.DTOs;
using ResAPI.Services.Interfaces;

namespace ResAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LaundrySlotController : ControllerBase
    {
        private readonly ILaundrySlotService _service;

        public LaundrySlotController(ILaundrySlotService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Washer")]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    message = "pageSize must be between 1 and 100."
                });
            }

            var result = await _service.GetAllAsync(page, pageSize);

            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetById(int id)
        {
            var slot = await _service.GetByIdAsync(id);

            if (slot is null)
            {
                return NotFound(new
                {
                    message = $"Laundry slot with id {id} was not found."
                });
            }

            return Ok(slot);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create(
            [FromBody] CreateLaundrySlotDTO dto)
        {
            try
            {
                var created = await _service.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = created.Id },
                    created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin,Manager,Washer")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateLaundrySlotDTO dto)
        {
            try
            {
                var updated = await _service.UpdateAsync(id, dto);

                if (updated is null)
                {
                    return NotFound(new
                    {
                        message = $"Laundry slot with id {id} was not found."
                    });
                }

                return Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}