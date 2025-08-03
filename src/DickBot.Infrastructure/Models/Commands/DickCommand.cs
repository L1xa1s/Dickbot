using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class DickCommand : ICommand
{
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/dick")) ?? false;

    public Task Execute(ITelegramBotClient client, Update update, IServiceProvider serviceProvider, CancellationToken token)
    {
        throw new NotImplementedException();
    }
}
