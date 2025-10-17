namespace JobMVC.DTOs
{
    public class JobCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string? Location { get; set; }
        public decimal Salary { get; set; }
        public int Experience { get; set; }
        public string? Description { get; set; }
    }
}
