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
    public async Task UpdateSize(long id, int size, CancellationToken cancellationToken)
    {
        await _context.Users
            .Where(i => i.Id == id)
            .ExecuteUpdateAsync(x => x
                .SetProperty(s => s.DickSize, s => s.DickSize + size),
                cancellationToken);
    }
    public async Task SetBan(long id, CancellationToken cancellationToken)
    {
        await _context.Users
            .Where (i => i.Id == id)
            .ExecuteUpdateAsync(x => x
                .SetProperty(t => t.TimeBan, DateTime.UtcNow.AddHours(TimeInterval.HOURS)),
                cancellationToken);
    }
    public async Task<DateTime?> GetBan(long id, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(t => t.TimeBan)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<int> GetDickSize(long id, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(s => s.DickSize)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<bool> ThisIdExist(long id, CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .AnyAsync(i => i.Id == id, cancellationToken);
    }
    public async Task<UserEntity[]> GetGlobalTop(CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .Take(10)
            .ToArrayAsync(cancellationToken);
    }
}
