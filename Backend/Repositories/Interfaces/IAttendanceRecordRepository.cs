using Backend.Models;

namespace Backend.Repositories.Interfaces
{
    public interface IAttendanceRecordRepository
    {
        Task<AttendanceRecords> GetByEmployeeAndDateAsync(int employeeId, DateOnly attendanceDate);
        Task<IEnumerable<AttendanceRecords>> GetByDateAsync(DateOnly attendanceDate);
        Task<AttendanceRecords> CreateAsync(AttendanceRecords record);
    }
}
