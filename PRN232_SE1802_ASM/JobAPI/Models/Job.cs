using SharedLibrary.CustomAttributes;
using System.ComponentModel.DataAnnotations;

namespace JobAPI.Models
{
    public class Job
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [CantContainAny("Online", "Part-time", ErrorMessage = "Title không được chứa từ 'Online' hoặc 'Part-time'.")]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Company { get; set; } = string.Empty;
        [Required]
        public string? Location { get; set; }
        [Required]
        public decimal Salary { get; set; }
        [Required]
        public int Experience { get; set; }
        [Required]
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}
