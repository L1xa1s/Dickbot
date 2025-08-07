using DickBot.Core;

namespace DickBot.Infrastructure;

public interface IUserRepository
{
    Task Create(UserEntity user, CancellationToken cancellationToken);
    Task<int> GetDickSize(long id, CancellationToken cancellationToken);
    Task<bool> ThisIdExist(long id, CancellationToken cancellationToken);
    Task UpdateSize(long id, int size, CancellationToken cancellationToken);
    Task SetBan(long id, CancellationToken cancellationToken);
    Task<DateTime?> GetBan(long id, CancellationToken cancellationToken);
    Task<UserEntity[]> GetGlobalTop(CancellationToken cancellationToken);
}