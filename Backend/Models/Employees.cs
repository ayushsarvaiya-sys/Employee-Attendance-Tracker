using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class Employees
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "FirstName Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "FirstName must be between 2 and 50 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "LastName Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "LastName must be between 2 and 50 characters")]
        public string LastName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [Required(ErrorMessage = "Email Required")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "PolicyId Required")]
        public int PolicyId { get; set; }

        [ForeignKey("PolicyId")]
        public Policies Policy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;

        public ICollection<AttendanceRecords> AttendanceRecords { get; set; } = new List<AttendanceRecords>();
    }
}
