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
        //[Authorize]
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
        //[Authorize]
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

        //[HttpPost("{id:int}", Name = "AnswerQuestion")]
        ////[Authorize]
        //[ProducesResponseType<AnswerQuestionRequestDto>(Status200OK)]
        //public async Task<IActionResult> Post(int id, [FromBody] AnswerQuestionRequestDto answerQuestionRequestDto)
        //{
        //    var result = await _questionService.AnswerQuestion(answerQuestionRequestDto.UserId, id,
        //        answerQuestionRequestDto.Answer);

        //    var response = new AnswerQuestionResponseDto
        //    {
        //        IsCorrect = result,
        //        Message = result ? "Correct answer!" : "Incorrect answer :("
        //    };

        //    return Ok(response);
        //}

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
