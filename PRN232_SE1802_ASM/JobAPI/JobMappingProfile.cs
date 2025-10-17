using AutoMapper;
using JobAPI.DTOs;
using JobAPI.Models;

namespace JobAPI
{
    public class JobMappingProfile : Profile
    {
        public JobMappingProfile()
        {
            CreateMap<JobCreateDto, Job>();
            CreateMap<JobUpdateDto, Job>();
            CreateMap<Job, JobReadDto>();
        }
    }
}
