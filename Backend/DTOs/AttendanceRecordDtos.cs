using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class AttendanceRecordCreateDto
    {
        [Required(ErrorMessage = "EmployeeId is required")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "AttendanceDate is required")]
        public DateOnly AttendanceDate { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [StringLength(20)]
        public string Status { get; set; } // Present, Absent

        [Required(ErrorMessage = "HoursWorked is required")]
        [Range(0, 24, ErrorMessage = "HoursWorked must be between 0 and 24")]
        public double HoursWorked { get; set; }
    }

    public class AttendanceRecordGetDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeFullName { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public string Status { get; set; }
        public double HoursWorked { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DailyAttendanceReportDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string PolicyName { get; set; }
        public double MinDailyHours { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public string Status { get; set; }
        public double HoursWorked { get; set; }
        public string DailyFlag { get; set; } // OK or PolicyViolation
    }
}
