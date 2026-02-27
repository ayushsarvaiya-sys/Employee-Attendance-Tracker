using Backend.DTOs;

namespace Backend.Services.Interfaces
{
    public interface IPolicyService
    {
        Task<List<PolicyGetDto>> GetAllAsync();
        Task<PolicyGetDto> GetByIdAsync(int id);
    }
}
