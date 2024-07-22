using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DevLearning.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuestionDto>>> Get()
        {
            var questions = await _questionService.GetQuestions();

            if (questions == null) return NotFound();

            return Ok(questions);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult> Get(int id)
        {
            var question = await _questionService.GetQuestionById(id);

            if (question == null) return NotFound("Question not found");

            return Ok(question);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] QuestionDto questionDto)
        {
            if (questionDto == null) return BadRequest("Invalid question data");

            await _questionService.Create(questionDto);

            return Created(string.Empty, questionDto);
        }

        [HttpPost("{id:int}")]
        public async Task<ActionResult> Post(int id, [FromBody] QuestionDto questionDto)
        {
            var question = await _questionService.GetQuestionById(id);

            if (question == null) return NotFound("Question not found");

            if (questionDto == null) return BadRequest("Invalid question data");

            await _questionService.Update(questionDto);

            return Ok(questionDto);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var question = await _questionService.GetQuestionById(id);

            if (question == null) return NotFound();

            await _questionService.Delete(id);

            return Ok(question);
        }
    }
}
