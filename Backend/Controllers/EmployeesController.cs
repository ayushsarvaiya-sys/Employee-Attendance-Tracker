using Backend.DTOs;
using Backend.Services.Interfaces;
using Backend.Utiles;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _service.GetAllAsync();
                return Ok(new ApiResponse(200, "Employees retrieved successfully", data));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError(400, ex.Message));
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeCreateDto dto)
        {
            try
            {
                var data = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetAll), new ApiResponse(201, "Employee created successfully", data));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiError(400, ex.Message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiError(404, ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiError(400, ex.Message));
            }
        }
    }
}
