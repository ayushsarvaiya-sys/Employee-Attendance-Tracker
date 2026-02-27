using Backend.Models;

namespace Backend.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employees>> GetAllAsync();
        Task<Employees> GetByIdAsync(int id);
        Task<Employees> GetByEmailAsync(string email);
        Task<Employees> CreateAsync(Employees employee);
    }
}
