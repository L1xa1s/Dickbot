using DickBot.Core;

namespace DickBot.UseCases;

public class DickService : IDickService
{
    //private readonly UserEntity _user;
    private readonly Random _random;
    public DickService()
    {
        //_user = user;
        _random = new();
    }
    public int GenerateSize()
    {
        return _random.Next(RangeDick.MIN, RangeDick.MAX + 1);
    }
    //public void SetSize()
    //{
    //    _user.AddSize(GenerateSize());
    //}
}