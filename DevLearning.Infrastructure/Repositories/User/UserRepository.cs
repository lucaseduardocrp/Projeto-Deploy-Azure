using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces.User;
using DevLearning.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DevLearning.Infrastructure.Repositories.User
{
    public class UserRepository : IUserRepository
    {
        ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserEntity> Create(UserEntity userEntity)
        {
            _context.Users.Add(userEntity);
            await _context.SaveChangesAsync();
            return userEntity;
        }

        public async Task<UserEntity> Delete(UserEntity userEntity)
        {
            _context.Remove(userEntity);
            await _context.SaveChangesAsync();
            return userEntity;
        }

        public async Task<UserEntity> GetById(int id)
        {
            return await _context.Users.FindAsync(id)
                ?? throw new ArgumentNullException(nameof(id), "Id can't be null");
        }

        public async Task<UserEntity> GetByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(user => user.Email == email)
                ?? throw new ArgumentNullException(nameof(email), "Email can't be null");
        }

        public async Task<IEnumerable<UserEntity>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<IEnumerable<UserEntity>> GetUsers(Expression<Func<UserEntity, bool>> query)
        {
            return await _context.Users.Where(query).ToListAsync();
        }

        public async Task<UserEntity> Update(UserEntity userEntity)
        {
            _context.Update(userEntity);
            await _context.SaveChangesAsync();
            return userEntity;
        }

        public async Task UpdateUsers(IEnumerable<UserEntity> users)
        {
            _context.Users.UpdateRange(users);
            await _context.SaveChangesAsync();
        }
    }
}
