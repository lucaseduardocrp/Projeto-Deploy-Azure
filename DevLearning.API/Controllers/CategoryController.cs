using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace DevLearning.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        [ProducesResponseType<IEnumerable<CategoryDto>>(Status200OK)]
        public async Task<IActionResult> Get()
        {
            var category = await _categoryService.GetCategories();

            if (category == null) return NotFound("Categories not found");

            return Ok(category);
        }

        [HttpGet("{id:int}", Name = "GetCategoryById")]
        [ProducesResponseType<CategoryDto>(Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var category = await _categoryService.GetCategoryById(id);

            if (category == null) return NotFound("Category not found");

            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CategoryDto categoryDto)
        {
            if (categoryDto == null) return BadRequest("Invalid Data");

            await _categoryService.Create(categoryDto);

            return new CreatedAtRouteResult("GetCategoryById", new { id = categoryDto.Id }, categoryDto);
        }


        [HttpPost("{id:int}")]
        public async Task<ActionResult> Post(int id, [FromBody] CategoryDto categoryDto)
        {
            if (id != categoryDto.Id) return BadRequest("Invalid Id");

            if (categoryDto == null) return BadRequest("Invalid Data");

            await _categoryService.Update(categoryDto);

            return Ok(categoryDto);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var category = await _categoryService.GetCategoryById(id);

            if (category == null) return NotFound("Not found category");

            await _categoryService.Delete(id);

            return Ok(category);
        }
    }
}
