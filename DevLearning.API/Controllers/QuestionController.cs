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
        private readonly IUserService _userService;

        public QuestionController(IQuestionService questionService, IUserService userService)
        {
            _questionService = questionService;
            _userService = userService;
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

        [HttpPost("{id:int}/answer-question", Name = "AnswerQuestion")]
        [Authorize]
        [ProducesResponseType<AnswerQuestionResponseDto>(Status200OK)]
        public async Task<IActionResult> Post(int id, [FromBody] AnswerQuestionRequestDto answerQuestionRequestDto)
        {
            var user = await _userService.GetById(answerQuestionRequestDto.UserId);

            if (user.PlayChances <= 0) return BadRequest("You dont have life left to play");
       
            var result = await _questionService.AnswerQuestion(id, answerQuestionRequestDto.UserId,
                answerQuestionRequestDto.AnswerId);

            await _userService.UserLevel(answerQuestionRequestDto.UserId);

            return Ok(result);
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
