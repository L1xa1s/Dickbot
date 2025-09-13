namespace DickBot.Infrastructure;

public class DeleteNonActiveUsers
{
    private readonly IUserRepository _user;
    public DeleteNonActiveUsers(IUserRepository user)
    {
        _user = user;
    }
    private async Task<IList<(long Id, long ChatId)>> GetAllNonActiveUsersAsync(CancellationToken cancellationToken)
    {
        var nonActiveUsers = await _user.GetIdsNonActiveUsersOver6Months(cancellationToken);
        return nonActiveUsers;
    }
    public async Task DeleteNonActiveUsersAsync(CancellationToken cancellationToken)
    {
        var nonActiveUsers = await GetAllNonActiveUsersAsync(cancellationToken);
        if (nonActiveUsers.Count < 1) return;
        await _user.DeleteNonActiveUsers(nonActiveUsers, cancellationToken);
    }
}
