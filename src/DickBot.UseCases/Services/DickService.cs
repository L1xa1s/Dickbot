using DickBot.Core;

namespace DickBot.UseCases;

public class DickService : IDickService
{
    private readonly Random _random;
    public DickService()
    {
        _random = new();
    }
    public int GenerateSize()
    {
        return _random.Next(RangeDick.MIN, RangeDick.MAX + 1);
    }
    public int GetMemberPosition(int dickSize, IReadOnlyList<UserEntity> array)
    {
        return array.BinarySearchDescUserEntity(dickSize) + 1;
    }
}