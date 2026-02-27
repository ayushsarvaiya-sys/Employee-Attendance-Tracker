using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class Policies
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "MinDailyHours Required")]
        [Range(0, 24, ErrorMessage = "MinDailyHours must be between 0 and 24")]
        public double MinDailyHours { get; set; }

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string Description { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Employees> Employees { get; set; } = new List<Employees>();
    }
}
