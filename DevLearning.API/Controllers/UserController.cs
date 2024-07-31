using DevLearning.API.Models;
using DevLearning.Application.DTOs.User;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Account;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace DevLearning.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IAuthenticate _authentication;
        private readonly IUserService _userService;

        public UserController(IAuthenticate authentication, IUserService userService)
        {
            _authentication = authentication;
            _userService = userService;
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType<UserDto>(Status200OK)]
        public async Task<IActionResult> Get(int id)
        {
            var user = await _userService.GetById(id);
            if (user is null) return NotFound("User not found");

            return Ok(user);
        }

        [HttpPost("CreateUser")]
        [ProducesResponseType<UserTokenDto>(Status200OK)]
        public async Task<IActionResult> CreateUser([FromBody] UserRegisterDto userRegisterDto)
        {
            if (userRegisterDto == null) return BadRequest("Invalid data");

            var emailExists = await _authentication.UserExists(userRegisterDto.Email);
            if (emailExists) return BadRequest("This email already has a registration.");

            var user = await _userService.Create(userRegisterDto);
            if (user == null) return BadRequest("Register error");

            var token = _authentication.GenerateToken(user.Id, userRegisterDto.Email);
            var userToken = new UserTokenDto
            {
                Token = token,
            };

            return Ok(userToken);
        }

        [HttpPost("LoginUser")]
        [ProducesResponseType<UserTokenDto>(Status200OK)]
        public async Task<IActionResult> Login([FromBody] UserLoginDto userLoginDto)
        {
            var emailExists = await _authentication.UserExists(userLoginDto.Email);
            if (!emailExists) return Unauthorized("User not exists");

            var result = await _authentication.Authenticate(userLoginDto.Email, userLoginDto.Password);
            if (!result) return Unauthorized("Invalid email or password.");

            var user = await _userService.GetByEmail(userLoginDto.Email);

            var token = _authentication.GenerateToken(user.Id, user.Email);
            var userToken = new UserTokenDto
            {
                Token = token,
            };

            return Ok(userToken);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(Status204NoContent)]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userService.GetById(id);
            if (user is null) return BadRequest("User not found");

            await _userService.Delete(id);
            return Ok();
        }
    }
}
