using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public abstract class CommandBase
{
    public abstract string Name { get; }
    public abstract string Description { get; }
    public bool CanExecute(Update update)
    {
        return (update.Message?.Text?.StartsWith(Name)) ?? false;
    }
    public abstract Task Execute(ITelegramBotClient client, Update update, CancellationToken token);
}