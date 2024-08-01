namespace DevLearning.Domain.Interfaces.User
{
    public interface IUserRepositoryFactory
    {
        IUserRepository CreateRepository();
    }
}
