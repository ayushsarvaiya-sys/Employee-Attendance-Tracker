using Backend.Data;
using Backend.Models;
using Backend.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repositories.Implementations
{
    public class AttendanceRecordRepository : IAttendanceRecordRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRecordRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AttendanceRecords> GetByEmployeeAndDateAsync(int employeeId, DateOnly attendanceDate)
        {
            return await _context.AttendanceRecords
                .AsNoTracking()
                .Where(a => a.EmployeeId == employeeId && a.AttendanceDate == attendanceDate && !a.IsDeleted)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<AttendanceRecords>> GetByDateAsync(DateOnly attendanceDate)
        {
            //return await _context.AttendanceRecords
            //    .AsNoTracking()
            //    .Include(a => a.Employee)
            //    .ThenInclude(e => e.Policy)
            //    .Where(a => a.AttendanceDate == attendanceDate && !a.IsDeleted)
            //    .OrderBy(a => a.EmployeeId)
            //    .ToListAsync();

            var result = from a in _context.AttendanceRecords.AsNoTracking()
                         join e in _context.Employees on a.EmployeeId equals e.Id
                         join p in _context.Policies on e.PolicyId equals p.Id
                         where a.AttendanceDate == attendanceDate
                            && !a.IsDeleted
                            && !e.IsDeleted
                            && !p.IsDeleted
                        orderby a.EmployeeId
                        select new AttendanceRecords
                        {
                            Id = a.Id,
                            EmployeeId = a.EmployeeId,
                            AttendanceDate = attendanceDate,
                            Status = a.Status,
                            HoursWorked = a.HoursWorked,
                            CreatedAt = a.CreatedAt,
                            IsDeleted = a.IsDeleted,

                            Employee = new Employees
                            {
                                Id = e.Id,
                                FirstName = e.FirstName,
                                LastName = e.LastName,
                                Email = e.Email,
                                PolicyId = e.PolicyId,
                                CreatedAt = e.CreatedAt,
                                IsDeleted = e.IsDeleted,

                                Policy = new Policies
                                {
                                    Id = p.Id,
                                    Name = p.Name,
                                    MinDailyHours = p.MinDailyHours,
                                    Description = p.Description,
                                    IsDeleted =  p.IsDeleted
                                }
                            }
                        };

            return await result.ToListAsync();
        }

        public async Task<AttendanceRecords> CreateAsync(AttendanceRecords record)
        {
            _context.AttendanceRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }
    }
}
