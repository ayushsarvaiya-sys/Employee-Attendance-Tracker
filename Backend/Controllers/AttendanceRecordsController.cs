using Backend.DTOs;
using Backend.Services.Interfaces;
using Backend.Utiles;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceRecordsController : ControllerBase
    {
        private readonly IAttendanceRecordService _service;

        public AttendanceRecordsController(IAttendanceRecordService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AttendanceRecordCreateDto dto)
        {
            try
            {
                var data = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(Create), new ApiResponse(201, "Attendance recorded successfully", data));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiError(409, ex.Message));
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new ApiError(400, ex.Message));
            }
        }
    }
}
