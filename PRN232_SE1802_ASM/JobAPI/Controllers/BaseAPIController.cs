using Microsoft.AspNetCore.Mvc;
using SharedLibrary.Services;

namespace JobAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class BaseAPIController<TGet, TCreate, TUpdate>(IBaseService<TGet, TCreate, TUpdate> baseService)
        : ControllerBase
    {
        protected readonly IBaseService<TGet, TCreate, TUpdate> _baseService = baseService;

        [HttpGet]
        public virtual async Task<ActionResult<List<TGet>>> GetAllAsync()
        {
            var result = await _baseService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TGet>> GetByIdAsync(int id)
        {
            var result = await _baseService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public virtual async Task<IActionResult> CreateAsync([FromBody] TCreate createDto)
        {
            await _baseService.CreateAsync(createDto);
            return Created();
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> UpdateAsync(int id, [FromBody] TUpdate updateDto)
        {
            await _baseService.UpdateAsync(id, updateDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> DeleteAsync(int id)
        {
            await _baseService.DeleteAsync(id);
            return NoContent();
        }
    }
}
