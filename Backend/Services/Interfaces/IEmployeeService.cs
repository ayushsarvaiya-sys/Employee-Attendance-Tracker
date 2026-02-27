using Backend.DTOs;

namespace Backend.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeGetDto>> GetAllAsync();
        Task<EmployeeGetDto> CreateAsync(EmployeeCreateDto dto);
    }
}
