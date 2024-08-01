using AutoMapper;
using DevLearning.API.Models;
using DevLearning.Application.DTOs.User;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces.User;
using System.Security.Cryptography;
using System.Text;

namespace DevLearning.Application.Services.User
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

        public async Task<UserRegisterDto> Create(UserRegisterDto registerDto)
        {
            var userEntity = _mapper.Map<UserEntity>(registerDto);

            if (registerDto.Password != null)
            {
                var hmac = new HMACSHA256();
                byte[] passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerDto.Password));
                byte[] passwordSalt = hmac.Key;

                userEntity.DecodePassword(passwordHash, passwordSalt);
            }

            var user = await _userRepository.Create(userEntity);
            return _mapper.Map<UserRegisterDto>(user);
        }

        public async Task Delete(int id)
        {
            var userEntity = await _userRepository.GetById(id);
            await _userRepository.Delete(userEntity);
        }

        public async Task<UserDto> GetById(int id)
        {
            var userEntity = await _userRepository.GetById(id);
            return _mapper.Map<UserDto>(userEntity);
        }

        public async Task<UserDto> GetByEmail(string email)
        {
            var userEntity = await _userRepository.GetByEmail(email);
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

        public async Task<UserDto> UserLevel(int userId)
        {
            var userEntity = await _userRepository.GetById(userId) ?? throw new Exception("User not found");

            userEntity.Level = CalculateLevel(userEntity.Experience);

            await _userRepository.Update(userEntity);

            return _mapper.Map<UserDto>(userEntity);
        }

        private static List<UserLevelRequirementDto> GenerateLevelRequirements(int maxLevel, int baseExperience)
        {
            var levelRequirements = new List<UserLevelRequirementDto>();

            for (int level = 1; level <= maxLevel; level++)
            {
                var experienceRequired = baseExperience * (int)Math.Pow(2, level - 1);

                levelRequirements.Add(new UserLevelRequirementDto
                {
                    Level = level,
                    ExperienceRequired = experienceRequired
                });
            }

            return levelRequirements;
        }

        private int CalculateLevel(int experience)
        {
            var levelRequirements = GenerateLevelRequirements(50, 300);

            for (int i = 0; i < levelRequirements.Count; i++)
            {
                if (experience < levelRequirements[i].ExperienceRequired)
                {
                    return levelRequirements[i].Level - 1;
                }
            }

            return levelRequirements.Last().Level;
        }
    }
}
