using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class EmployeeCreateDto
    {
        [Required(ErrorMessage = "FirstName is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "FirstName must be between 2 and 50 characters")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "LastName is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "LastName must be between 2 and 50 characters")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email format is invalid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "PolicyId is required")]
        public int PolicyId { get; set; }
    }

    public class EmployeeGetDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int PolicyId { get; set; }
        public string PolicyName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
