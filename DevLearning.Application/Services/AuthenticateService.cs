using DevLearning.CrossCutting.IoC.Utils;
using DevLearning.Domain.Account;
using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace DevLearning.Infrastructure.Identity
{
    public class AuthenticateService : IAuthenticate
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthenticateService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<bool> Authenticate(string email, string password)
        {
            var user = await _userRepository.GetUsers(x => x.Email.ToLower() == email.ToLower());

            if (user.Any()) return false;

            var hmac = new HMACSHA256(user.FirstOrDefault()!.PasswordSalt!);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            for (int x = 0; x < computedHash.Length; x++)
            {
                if (computedHash[x] != user.FirstOrDefault()?.PasswordHash[x]) return false;
            }

            return true;
        }

        public async Task<bool> UserExists(string email)
        {
            var user = await _userRepository.GetUsers(x => x.Email.ToLower() == email.ToLower());

            if (!user.Any()) return false;

            return true;
        }

        public string GenerateToken(int id, string email)
        {
            return new GenerateToken(_configuration).Generate(id, email);       
        }

        public async Task<UserEntity> GetUserByEmail(string email)
        {
            return await _userRepository.GetByEmail(email);  
        }
    }
}
