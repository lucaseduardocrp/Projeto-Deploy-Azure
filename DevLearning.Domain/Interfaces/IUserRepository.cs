using DevLearning.Domain.Entities;
using System.Linq.Expressions;

namespace DevLearning.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserEntity>> GetUsers();
        Task<IEnumerable<UserEntity>> GetUsers(Expression<Func<UserEntity, bool>> query);
        Task<UserEntity> GetById(int id);
        Task<UserEntity> GetByEmail(string email);
        Task<UserEntity> Create(UserEntity userEntity);
        Task<UserEntity> Update(UserEntity userEntity);
        Task<UserEntity> Delete(UserEntity userEntity);
    }
}
