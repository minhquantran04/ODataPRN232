using AutoMapper;
using JobAPI.DTOs;
using JobAPI.Models;
using JobAPI.Repository;
using SharedLibrary.Services;



namespace JobAPI.Service
{
    public interface IJobService : IBaseService<JobReadDto, JobCreateDto, JobUpdateDto>;
    public class JobService(IJobRepository jobRepository, IMapper mapper)
        : BaseService<Job, JobReadDto, JobCreateDto, JobUpdateDto>(jobRepository, mapper),
            IJobService;
}

