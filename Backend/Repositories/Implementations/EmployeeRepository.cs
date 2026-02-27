using Backend.Data;
using Backend.Models;
using Backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories.Implementations
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employees>> GetAllAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .Include(e => e.Policy)
                .Where(e => !e.IsDeleted)
                .OrderBy(e => e.Id)
                .ToListAsync();
        }

        public async Task<Employees> GetByIdAsync(int id)
        {
            return await _context.Employees
                .AsNoTracking()
                .Include(e => e.Policy)
                .Where(e => e.Id == id && !e.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<Employees> GetByEmailAsync(string email)
        {
            return await _context.Employees
                .AsNoTracking()
                .Include(e => e.Policy)
                .Where(e => e.Email == email && !e.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<Employees> CreateAsync(Employees employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }
    }
}
