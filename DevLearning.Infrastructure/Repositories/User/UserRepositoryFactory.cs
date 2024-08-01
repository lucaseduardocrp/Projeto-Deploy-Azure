using DevLearning.Domain.Interfaces.User;
using Microsoft.Extensions.DependencyInjection;

namespace DevLearning.Infrastructure.Repositories.User
{
    public class UserRepositoryFactory : IUserRepositoryFactory
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public UserRepositoryFactory(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public IUserRepository CreateRepository()
        {
            var scope = _serviceScopeFactory.CreateScope();
            return scope.ServiceProvider.GetRequiredService<IUserRepository>();
        }
    }
}
