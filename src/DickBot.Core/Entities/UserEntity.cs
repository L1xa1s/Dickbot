namespace DickBot.Core;

public class UserEntity(long id)
{
    public readonly long Id = id;
    public int DickSize { get; private set; }
    public DateTime TimeBan { get; set; }
    public void AddSize(int size)
    {
        DickSize += size;
    }
}
