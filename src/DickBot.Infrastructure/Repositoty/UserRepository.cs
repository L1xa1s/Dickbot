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
            .Where(x => chatId == null || x.ChatId == chatId)
            .OrderByDescending(x => x.DickSize)
            .Take(10)
            .ToArrayAsync(cancellationToken);
    }
    public async Task<UserEntity[]> GetGroupMembers(long chatId, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(x => x.ChatId == chatId)
            .OrderByDescending(x => x.DickSize)
            .ToArrayAsync();
    }
}