using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserEntity>> GetUsers();
        Task<UserEntity> GetById(Guid id);
        Task<UserEntity> Create(UserEntity userEntity);
        Task<UserEntity> Update(UserEntity userEntity);
        Task<UserEntity> Delete(UserEntity userEntity);
    }
}
