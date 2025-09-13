using DickBot.Core;

namespace DickBot.Infrastructure;

public interface IUserRepository
{
    Task Create(UserEntity user, CancellationToken cancellationToken);
    Task<int> GetDickSize(long id, long chatId, CancellationToken cancellationToken);
    Task<bool> ThisIdExist(long id, long chatId, CancellationToken cancellationToken);
    Task UpdateSize(long id, long chatId, int size, CancellationToken cancellationToken);
    Task SetBan(long id, long chatId, CancellationToken cancellationToken);
    Task<DateTime> GetBan(long id, long chatId, CancellationToken cancellationToken);
    Task<UserEntity[]> GetTopArray(CancellationToken cancellationToken, long? chatId = null);
    Task<UserEntity[]> GetGroupMembers(long chatId, CancellationToken cancellationToken);
    Task<UserEntity[]> GetActiveUsers(CancellationToken cancellationToken);
    Task<(long Id, long ChatId)[]> GetIdsNonActiveUsersOver6Months(CancellationToken cancellationToken);
    Task DeleteNonActiveUsers(IList<(long Id, long ChatId)> usersIds, CancellationToken cancellationToken);
    Task SaveEditingUser(UserEntity user,CancellationToken cancellationToken);
}