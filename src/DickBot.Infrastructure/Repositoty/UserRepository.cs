using DickBot.Core;
using Microsoft.EntityFrameworkCore;

namespace DickBot.Infrastructure;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _context;
    public UserRepository(UserDbContext context)
    {
        _context = context;
    }
    public async Task Create(UserEntity user, CancellationToken cancellationToken)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task UpdateSize(long id, long chatId, int size, CancellationToken cancellationToken)
    {
        await _context.Users
            .Where(i => i.Id == id && i.ChatId == chatId)
            .ExecuteUpdateAsync(x => x
                .SetProperty(s => s.DickSize, s => s.DickSize + size),
                cancellationToken);
    }
    public async Task SetBan(long id, long chatId, CancellationToken cancellationToken)
    {
        await _context.Users
            .Where (i => i.Id == id && i.ChatId == chatId)
            .ExecuteUpdateAsync(x => x
                .SetProperty(t => t.TimeBan, DateTime.UtcNow.AddHours(TimeInterval.HOURS)),
                cancellationToken);
    }
    public async Task<DateTime> GetBan(long id, long chatId, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(i => i.Id == id && i.ChatId == chatId)
            .Select(t => t.TimeBan)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<int> GetDickSize(long id, long chatId, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(i => i.Id == id && i.ChatId == chatId)
            .Select(s => s.DickSize)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<bool> ThisIdExist(long id, long chatId, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .AnyAsync(i => i.Id == id && i.ChatId == chatId, cancellationToken);
    }
    public async Task<UserEntity[]> GetTopArray(CancellationToken cancellationToken, long? chatId = null)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(x => (chatId == null || x.ChatId == chatId) && x.IsActive)
            .OrderByDescending(x => x.DickSize)
            .Take(10)
            .ToArrayAsync(cancellationToken);
    }
    public async Task<UserEntity[]> GetGroupMembers(long chatId, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(x => x.ChatId == chatId && x.IsActive)
            .OrderByDescending(x => x.DickSize)
            .ToArrayAsync();
    }
    public async Task<UserEntity[]> GetActiveUsers(CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(x => x.IsActive)
            .ToArrayAsync(cancellationToken);
    }
    public async Task<(long Id, long ChatId)[]> GetIdsNonActiveUsersOver6Months(CancellationToken cancellationToken)
    {
        var result = await _context.Users
            .AsNoTracking()
            .Where(x => !x.IsActive && x.LeftTime <= DateTime.UtcNow.AddMonths(-6))
            .Select(x => new { x.Id, x.ChatId })
            .ToArrayAsync(cancellationToken);

        return result.Select(x => (x.Id, x.ChatId)).ToArray();
    }

    public async Task SaveEditingUser(UserEntity user,CancellationToken cancellationToken)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteNonActiveUsers(IList<(long Id, long ChatId)> usersIds, CancellationToken cancellationToken)
    {
        var ids = usersIds.Select(x => x.Id).ToList();
        var chatIds = usersIds.Select(x => x.ChatId).ToList();

        await _context.Users
            .Where(u => ids.Contains(u.Id) && chatIds.Contains(u.ChatId))
            .ExecuteDeleteAsync(cancellationToken);
    }
}