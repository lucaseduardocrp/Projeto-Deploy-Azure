using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevLearning.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnswerController : ControllerBase
    {
        private readonly IAnswerService _answerService;

        public AnswerController(IAnswerService answerService)
        {
            _answerService = answerService;
        }

        [HttpGet]
        [ProducesResponseType<IEnumerable<AnswerDto>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get()
        {
            var answers = await _answerService.GetAnswers();

            if (answers == null) return NotFound("Answers not found");

            return Ok(answers);
        }

        [HttpGet("{id:int}", Name = "GetAnswerById")]
        [ProducesResponseType<AnswerDto>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var answer = await _answerService.GetAnswerById(id);

            if (answer == null) return NotFound("Answer not found");

            return Ok(answer);
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType<AnswerDto>(StatusCodes.Status201Created)]
        public async Task<IActionResult> Post([FromBody] AnswerDto answerDto)
        {
            if (answerDto == null) return BadRequest("Invalid Data");

            await _answerService.Create(answerDto);

            return Ok(answerDto);
        }


        [HttpPost("{id:int}", Name = "AnswerUpdate")]
        [Authorize]
        [ProducesResponseType<AnswerDto>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Post(int id, [FromBody] AnswerDto answerDto)
        {
            if (id != answerDto.Id) return BadRequest("Invalid Id");

            if (answerDto == null) return BadRequest("Invalid Data");

            await _answerService.Update(answerDto);

            return Ok(answerDto);
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id)
        {
            var answer = await _answerService.GetAnswerById(id);

            if (answer == null) return NotFound("Not found answer");

            await _answerService.Delete(id);

            return Ok(answer);
        }
    }
}
