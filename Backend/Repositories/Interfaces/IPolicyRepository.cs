using Backend.Models;

namespace Backend.Repositories.Interfaces
{
    public interface IPolicyRepository
    {
        Task<IEnumerable<Policies>> GetAllAsync();
        Task<Policies> GetByIdAsync(int id);
    }
}
