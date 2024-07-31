using DevLearning.API.Models;
using DevLearning.Application.DTOs.User;

namespace DevLearning.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> UserLevel(int userId);
        Task<IEnumerable<UserDto>> GetUsers();
        Task<UserDto> GetById(int id);
        Task<UserDto> GetByEmail(string email);
        Task<UserRegisterDto> Create(UserRegisterDto registerDto);
        Task Update(UserDto userDto);
        Task Delete(int id);
    }
}
