using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;

namespace DevLearning.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task Create(UserDto userDto)
        {
            var userEntity = _mapper.Map<UserEntity>(userDto);
            await _userRepository.Create(userEntity);
        }

        public async Task Delete(Guid id)
        {
            var userEntity = await _userRepository.GetById(id);
            await _userRepository.Delete(userEntity);
        }

        public async Task<UserDto> GetById(Guid id)
        {
            var userEntity = await _userRepository.GetById(id);
            return _mapper.Map<UserDto>(userEntity);
        }

        public async Task<IEnumerable<UserDto>> GetUsers()
        {
            var userEntity = await _userRepository.GetUsers();
            return _mapper.Map<IEnumerable<UserDto>>(userEntity);
        }

        public async Task Update(UserDto userDto)
        {
            var userEntity = _mapper.Map<UserEntity>(userDto);
            await _userRepository.Update(userEntity);
        }
    }
}
