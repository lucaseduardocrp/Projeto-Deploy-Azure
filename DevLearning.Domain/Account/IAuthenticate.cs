using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Account
{
    public interface IAuthenticate
    {
        Task<UserEntity> GetUserByEmail(string email);
        Task<bool> Authenticate(string email, string password);
        Task<bool> UserExists(string email);
        public string GenerateToken(int id, string email);
    }
}
