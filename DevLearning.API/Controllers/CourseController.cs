using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace DevLearning.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType<IEnumerable<CourseDto>>(Status200OK)]
        public async Task<IActionResult> Get()
        {
            var courses = await _courseService.GetCourses();

            if (courses == null) return NotFound("Courses not found");

            return Ok(courses);
        }

        [HttpGet("{id:int}", Name = "GetCourseById")]
        public async Task<ActionResult<CourseDto>> Get(int id)
        {
            var course = await _courseService.GetCourseById(id);

            if (course == null) return NotFound("Course not found");

            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CourseDto courseDto)
        {
            if (courseDto == null) return BadRequest("Invalid Data");

            await _courseService.Create(courseDto);

            return Created(string.Empty, courseDto);
        }

        [HttpPost("{id:int}")]
        public async Task<ActionResult> Post(int id, [FromBody] CourseDto courseDto)
        {
            if (courseDto == null) return BadRequest("Invalid Data");

            await _courseService.Update(courseDto);

            return Created(string.Empty, courseDto);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var course = await _courseService.GetCourseById(id);

            if (course == null) return NotFound("Not found course");

            await _courseService.Delete(id);

            return Ok(course);
        }
    }
}



