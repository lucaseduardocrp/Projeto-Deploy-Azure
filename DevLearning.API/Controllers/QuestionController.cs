using DevLearning.Application.DTOs.Question;
using DevLearning.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.AspNetCore.Http.StatusCodes;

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
        [Authorize]
        [ProducesResponseType<IEnumerable<QuestionDto>>(Status200OK)]
        public async Task<IActionResult> Get()
        {
            var questions = await _questionService.GetQuestions();

            if (questions == null) return NotFound();

            return Ok(questions);
        }

        [HttpGet("{id:int}")]
        [Authorize]
        [ProducesResponseType<QuestionDto>(Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var question = await _questionService.GetQuestionById(id);

            if (question == null) return NotFound("Question not found");

            return Ok(question);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType<QuestionDto>(Status200OK)]
        public async Task<IActionResult> Post([FromBody] QuestionDto questionDto)
        {
            if (questionDto == null) return BadRequest("Invalid question data");

            await _questionService.Create(questionDto);

            return Created(string.Empty, questionDto);
        }

        [HttpPost("{id:int}")]
        [Authorize]
        [ProducesResponseType<QuestionDto>(Status200OK)]
        public async Task<IActionResult> Post(int id, [FromBody] QuestionDto questionDto)
        {
            var question = await _questionService.GetQuestionById(id);

            if (question == null) return NotFound("Question not found");

            if (questionDto == null) return BadRequest("Invalid question data");

            await _questionService.Update(questionDto);

            return Ok(questionDto);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType<AnswerQuestionRequestDto>(Status200OK)]
        public async Task<IActionResult> Post(int id, [FromBody] AnswerQuestionRequestDto answerQuestionRequestDto)
        {
            var result = await _questionService.AnswerQuestion(answerQuestionRequestDto.UserId, id,
                answerQuestionRequestDto.Answer);

            if (result) return Ok(new { Message = "Correct answer!" });

            else return Ok(new { message = "Incorrect answer." });
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        [ProducesResponseType<QuestionDto>(Status204NoContent)]
        public async Task<IActionResult> Delete(int id)
        {
            var question = await _questionService.Delete(id);

            if (question == null) return NotFound();

            return Ok(question);
        }
    }
}
