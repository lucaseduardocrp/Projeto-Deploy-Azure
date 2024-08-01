using DevLearning.Domain.Interfaces.User;
using Microsoft.Extensions.Hosting;

public class UserPlayChancesRecoveryService : IHostedService, IDisposable
{
    private readonly IUserRepositoryFactory _userRepositoryFactory;
    private Timer? _timer;

    public UserPlayChancesRecoveryService(IUserRepositoryFactory userRepositoryFactory)
    {
        _userRepositoryFactory = userRepositoryFactory;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _timer = new Timer(RecoveryPlayChancesCallback!, null, TimeSpan.Zero, TimeSpan.FromMinutes(30));
        return Task.CompletedTask;
    }

    private async void RecoveryPlayChancesCallback(object state)
    {
        await RecoveryPlayChances();
    }

    private async Task RecoveryPlayChances()
    {
        var userRepository = _userRepositoryFactory.CreateRepository();
        var users = await userRepository.GetUsers();
        foreach (var user in users)
        {
            user.CheckAndRecoverPlayChances();
        }

        await userRepository.UpdateUsers(users);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}
