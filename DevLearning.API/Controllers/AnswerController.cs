using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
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
        public async Task<ActionResult<IEnumerable<AnswerDto>>> Get()
        {
            var answers = await _answerService.GetAnswers();

            if (answers == null) return NotFound("Answers not found");

            return Ok(answers);
        }

        [HttpGet("{id:int}", Name = "GetAnswerById")]
        public async Task<ActionResult<AnswerDto>> Get(int id)
        {
            var answer = await _answerService.GetAnswerById(id);

            if (answer == null) return NotFound("Answer not found");

            return Ok(answer);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] AnswerDto answerDto)
        {
            if (answerDto == null) return BadRequest("Invalid Data");

            await _answerService.Create(answerDto);

            return new CreatedAtRouteResult("GetAnswerById", new { id = answerDto.Id }, answerDto);
        }


        [HttpPost("{id:int}", Name = "AnswerUpdate")]
        public async Task<ActionResult> Post(int id, [FromBody] AnswerDto answerDto)
        {
            if (id != answerDto.Id) return BadRequest("Invalid Id");

            if (answerDto == null) return BadRequest("Invalid Data");

            await _answerService.Update(answerDto);

            return Ok(answerDto);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var answer = await _answerService.GetAnswerById(id);

            if (answer == null) return NotFound("Not found answer");

            await _answerService.Delete(id);

            return Ok(answer);
        }
    }
}
