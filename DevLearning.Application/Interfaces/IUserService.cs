using DevLearning.Application.DTOs;

namespace DevLearning.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetUsers();
        Task<UserDto> GetById(Guid id);
        Task Create(UserDto userDto);
        Task Update(UserDto userDto);
        Task Delete(Guid id);
    }
}
