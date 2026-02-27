using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class AttendanceRecords
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employees Employee { get; set; }

        [Required(ErrorMessage = "AttendanceDate Required")]
        public DateOnly AttendanceDate { get; set; }

        [Required(ErrorMessage = "Status Required")]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters")]
        public string Status { get; set; } // Present, Absent, ShortHours

        [Required(ErrorMessage = "HoursWorked Required")]
        [Range(0, 24, ErrorMessage = "HoursWorked must be between 0 and 24")]
        public double HoursWorked { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;
    }
}
