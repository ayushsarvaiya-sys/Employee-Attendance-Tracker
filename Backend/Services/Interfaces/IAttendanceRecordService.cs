using Backend.DTOs;

namespace Backend.Services.Interfaces
{
    public interface IAttendanceRecordService
    {
        Task<AttendanceRecordGetDto> CreateAsync(AttendanceRecordCreateDto dto);
        Task<List<DailyAttendanceReportDto>> GetDailyReportAsync(DateOnly date);
    }
}
