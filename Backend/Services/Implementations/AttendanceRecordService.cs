using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Backend.Repositories.Interfaces;
using Backend.Services.Interfaces;

namespace Backend.Services.Implementations
{
    public class AttendanceRecordService : IAttendanceRecordService
    {
        private readonly IAttendanceRecordRepository _repository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IPolicyRepository _policyRepository;
        private readonly IMapper _mapper;

        public AttendanceRecordService(
            IAttendanceRecordRepository repository,
            IEmployeeRepository employeeRepository,
            IPolicyRepository policyRepository,
            IMapper mapper)
        {
            _repository = repository;
            _employeeRepository = employeeRepository;
            _policyRepository = policyRepository;
            _mapper = mapper;
        }

        public async Task<AttendanceRecordGetDto> CreateAsync(AttendanceRecordCreateDto dto)
        {
            if (dto.EmployeeId <= 0)
                throw new ArgumentException("Invalid employee ID");

            // Validate employee exists
            var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId);
            if (employee == null)
                throw new KeyNotFoundException("Employee not found");

            // For duplicate attendance (one per employee per date)
            var existingRecord = await _repository.GetByEmployeeAndDateAsync(dto.EmployeeId, dto.AttendanceDate);
            if (existingRecord != null)
                throw new InvalidOperationException("Attendance record already exists for this employee on this date");

            // Validate HoursWorked
            if (dto.HoursWorked < 0 || dto.HoursWorked > 24)
                throw new ArgumentException("HoursWorked must be between 0 and 24");

            var record = new AttendanceRecords
            {
                EmployeeId = dto.EmployeeId,
                AttendanceDate = dto.AttendanceDate,
                HoursWorked = dto.HoursWorked,
                IsDeleted = false
            };

            if (dto.Status.ToLower() == "absent")
            {
                record.HoursWorked = 0;
                record.Status = "Absent";
            }
            else if (dto.Status.ToLower() == "present")
            {
                var policy = employee.Policy;
                if (policy == null)
                {
                    policy = await _policyRepository.GetByIdAsync(employee.PolicyId);
                }

                if (dto.HoursWorked < policy.MinDailyHours)
                {
                    record.Status = "ShortHours";
                }
                else
                {
                    record.Status = "Present";
                }
            }
            else
            {
                throw new ArgumentException("Invalid status. Must be 'Present' or 'Absent'");
            }

            var created = await _repository.CreateAsync(record);
            return _mapper.Map<AttendanceRecordGetDto>(created);
        }

        public async Task<List<DailyAttendanceReportDto>> GetDailyReportAsync(DateOnly date)
        {
            var records = await _repository.GetByDateAsync(date);

            var report = records.Select(r => new DailyAttendanceReportDto
            {
                EmployeeId = r.EmployeeId,
                FullName = $"{r.Employee.FirstName} {r.Employee.LastName}",
                PolicyName = r.Employee.Policy.Name,
                MinDailyHours = r.Employee.Policy.MinDailyHours,
                AttendanceDate = r.AttendanceDate,
                Status = r.Status,
                HoursWorked = r.HoursWorked,
                DailyFlag = r.Status == "ShortHours" ? "PolicyViolation" : "OK"
            }).ToList();

            return report;
        }
    }
}
