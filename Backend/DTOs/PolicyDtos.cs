using System.ComponentModel.DataAnnotations;

namespace Backend.DTOs
{
    public class PolicyGetDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double MinDailyHours { get; set; }
        public string Description { get; set; }
    }
}
