namespace DickBot.Core;

public class UserEntity(long id, long chatId)
{
    public readonly long Id = id;
    public readonly long ChatId = chatId;
    public int DickSize { get; private set; }
    public DateTime TimeBan { get; set; } = DateTime.MinValue;
    public bool IsActive { get; private set; } = true;
    public DateTime? LeftTime { get; private set; }
    public void AddSize(int size)
    {
        DickSize += size;
    }
    public void SetLeftTime()
    {
        if (!IsActive)
        {
            LeftTime = DateTime.UtcNow;
        }
    }
    public void ToggleActive() => IsActive = !IsActive;
}
