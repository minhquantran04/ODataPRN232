using JobAPI.DTOs;
using JobAPI.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace JobAPI.Controllers
{
    public class JobsController : ODataController
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [EnableQuery(PageSize = 10)]
        public async Task<IQueryable<JobReadDto>> Get()
        {
            var data = await _jobService.GetAllAsync();
            return data.AsQueryable();
        }

        [EnableQuery]
        public async Task<IActionResult> Get([FromRoute] int key)
        {
            try
            {
                var item = await _jobService.GetByIdAsync(key);
                return Ok(item);
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
