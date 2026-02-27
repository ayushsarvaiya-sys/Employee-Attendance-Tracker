using Backend.Services.Interfaces;
using Backend.Utiles;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IAttendanceRecordService _service;

        public ReportsController(IAttendanceRecordService service)
        {
            _service = service;
        }

        [HttpGet("daily-attendance")]
        public async Task<IActionResult> GetDailyAttendanceReport([FromQuery] string date)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(date))
                    return BadRequest(new ApiError(400, "Date parameter is required in format YYYY-MM-DD"));

                if (!DateOnly.TryParse(date, out var attendanceDate))
                    return BadRequest(new ApiError(400, "Invalid date format. Please use YYYY-MM-DD"));

                var report = await _service.GetDailyReportAsync(attendanceDate);
                
                if (!report.Any())
                    return Ok(new ApiResponse(200, "No attendance records found for the specified date", new List<object>()));

                return Ok(new ApiResponse(200, "Daily attendance report retrieved successfully", report));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError(400, ex.Message));
            }
        }
    }
}
