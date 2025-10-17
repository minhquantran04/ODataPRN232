using AutoMapper;
using JobMVC.APIService;
using JobMVC.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace JobMVC.Controllers
{
    public class JobController(IJobApiService jobApiService, IMapper mapper)
         : BaseMvcController<JobReadDto, JobCreateDto, JobUpdateDto>(jobApiService, mapper)
    {
        [HttpGet]
        [Route("Job")]
        [Route("Job/Index")]
        public new async Task<IActionResult> Index(
            int pageIndex = 1,
            string searchTerm = "",
            string sortBy = "CreatedAt",
            string sortOrder = "desc")
        {
            var result = await jobApiService.GetJobsWithODataAsync(pageIndex, 10, searchTerm, sortBy, sortOrder);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;
            return View(result);
        }
    }
}
