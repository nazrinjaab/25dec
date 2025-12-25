
using Microsoft.AspNetCore.Mvc;
using OnionPronia.Application.DTOs.Categories;
using OnionPronia.Application.Interfaces.Services;

namespace OnionPronia.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {


        private readonly ICategoryService _service;

        public CategoriesController(ICategoryService service)
        {

            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int page, int take)
        {



            return Ok(await _service.GetAllAsync(page, take));
        }
        [HttpGet("{id}")]

        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id < 1) return BadRequest();

            return Ok(await _service.GetByIdAsync(id));
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] PostCategoryDto categoryDto)
        {

            await _service.CreateAsync(categoryDto);
            return Created();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int? id, [FromForm] PutCategoryDto categoryDto)
        {
            if (id == null || id < 1) return BadRequest();
            await _service.UpdateAsync(id.Value, categoryDto);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int? id)
        {

            if (id == null || id < 1) return BadRequest();
            await _service.DeleteAsync(id.Value);
            return NoContent();
        }
    }
}
