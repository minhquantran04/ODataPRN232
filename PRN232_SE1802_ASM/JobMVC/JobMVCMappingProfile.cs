using AutoMapper;

using JobMVC.DTOs;

namespace JobMVC
{
    public class JobMVCMappingProfile : Profile
    {
        public JobMVCMappingProfile()
        {
            CreateMap<JobReadDto, JobCreateDto>().ReverseMap();
            CreateMap<JobReadDto, JobUpdateDto>().ReverseMap();
        }

    }
}
