namespace DickBot.Core;

public sealed class TelegramBotOptions
{
    public string Name { get; init; } = null!;
    public string Token { get; init; } = string.Empty;
}