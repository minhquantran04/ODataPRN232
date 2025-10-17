using JobAPI.Data;
using JobAPI.Models;
using SharedLibrary.Repositories;

namespace JobAPI.Repository
{
    public interface IJobRepository : IRepository<Job>;

    public class JobRepository(JobDbContext dbContext) : Repository<Job>(dbContext), IJobRepository;
}
