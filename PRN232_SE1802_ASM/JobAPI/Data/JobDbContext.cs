using JobAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobAPI.Data
{
    public class JobDbContext : DbContext
    {
        public JobDbContext(DbContextOptions<JobDbContext> options) : base(options)
        {
        }

        public DbSet<Job> Jobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed 20 dữ liệu mẫu với giá trị DateTime cố định
            modelBuilder.Entity<Job>().HasData(
                new Job { Id = 1, Title = "Backend Developer", Company = "FPT Software", Location = "Ho Chi Minh", Salary = 1500, Experience = 2, Description = "Develop backend services using .NET Core", CreatedAt = new DateTime(2025, 9, 23) },
                new Job { Id = 2, Title = "Frontend Developer", Company = "VNG Corporation", Location = "Ho Chi Minh", Salary = 1400, Experience = 1, Description = "Build UI with ReactJS", CreatedAt = new DateTime(2025, 9, 24) },
                new Job { Id = 3, Title = "Full Stack Developer", Company = "Viettel", Location = "Ha Noi", Salary = 2000, Experience = 3, Description = "Full stack development with .NET and React", CreatedAt = new DateTime(2025, 9, 25) },
                new Job { Id = 4, Title = "DevOps Engineer", Company = "Grab Vietnam", Location = "Ho Chi Minh", Salary = 2200, Experience = 4, Description = "Manage CI/CD pipelines", CreatedAt = new DateTime(2025, 9, 26) },
                new Job { Id = 5, Title = "Data Engineer", Company = "Shopee", Location = "Ho Chi Minh", Salary = 1800, Experience = 2, Description = "Build data pipelines", CreatedAt = new DateTime(2025, 9, 27) },
                new Job { Id = 6, Title = "Mobile Developer", Company = "Tiki", Location = "Ha Noi", Salary = 1600, Experience = 2, Description = "Develop mobile apps with Flutter", CreatedAt = new DateTime(2025, 9, 28) },
                new Job { Id = 7, Title = "QA Engineer", Company = "Sendo", Location = "Da Nang", Salary = 1200, Experience = 1, Description = "Test automation", CreatedAt = new DateTime(2025, 9, 29) },
                new Job { Id = 8, Title = "System Analyst", Company = "MISA", Location = "Ha Noi", Salary = 1700, Experience = 3, Description = "Analyze system requirements", CreatedAt = new DateTime(2025, 9, 30) },
                new Job { Id = 9, Title = "Technical Lead", Company = "Nash Tech", Location = "Ho Chi Minh", Salary = 3000, Experience = 5, Description = "Lead technical team", CreatedAt = new DateTime(2025, 10, 1) },
                new Job { Id = 10, Title = "Product Manager", Company = "Lazada", Location = "Ho Chi Minh", Salary = 2500, Experience = 4, Description = "Manage product development", CreatedAt = new DateTime(2025, 10, 2) },
                new Job { Id = 11, Title = "Business Analyst", Company = "FPT", Location = "Ha Noi", Salary = 1500, Experience = 2, Description = "Analyze business processes", CreatedAt = new DateTime(2025, 10, 3) },
                new Job { Id = 12, Title = "UX/UI Designer", Company = "Gapo", Location = "Ho Chi Minh", Salary = 1300, Experience = 2, Description = "Design user interfaces", CreatedAt = new DateTime(2025, 10, 4) },
                new Job { Id = 13, Title = "Security Engineer", Company = "Vietcombank", Location = "Ha Noi", Salary = 2400, Experience = 4, Description = "Implement security measures", CreatedAt = new DateTime(2025, 10, 5) },
                new Job { Id = 14, Title = "Machine Learning Engineer", Company = "VinAI", Location = "Ha Noi", Salary = 2800, Experience = 3, Description = "Build ML models", CreatedAt = new DateTime(2025, 10, 6) },
                new Job { Id = 15, Title = "Cloud Architect", Company = "CMC", Location = "Da Nang", Salary = 3200, Experience = 6, Description = "Design cloud infrastructure", CreatedAt = new DateTime(2025, 10, 7) },
                new Job { Id = 16, Title = "Database Administrator", Company = "TMA Solutions", Location = "Ho Chi Minh", Salary = 1600, Experience = 3, Description = "Manage databases", CreatedAt = new DateTime(2025, 10, 8) },
                new Job { Id = 17, Title = "Scrum Master", Company = "KMS Technology", Location = "Ho Chi Minh", Salary = 2100, Experience = 4, Description = "Facilitate Agile teams", CreatedAt = new DateTime(2025, 10, 9) },
                new Job { Id = 18, Title = "Network Engineer", Company = "Viettel", Location = "Ha Noi", Salary = 1500, Experience = 2, Description = "Design network infrastructure", CreatedAt = new DateTime(2025, 10, 10) },
                new Job { Id = 19, Title = "Blockchain Developer", Company = "Coin98", Location = "Ho Chi Minh", Salary = 2600, Experience = 3, Description = "Develop blockchain solutions", CreatedAt = new DateTime(2025, 10, 11) },
                new Job { Id = 20, Title = "AI Engineer", Company = "VinBigData", Location = "Ha Noi", Salary = 2900, Experience = 4, Description = "Develop AI applications", CreatedAt = new DateTime(2025, 10, 12) }
            );
        }
    }
}
