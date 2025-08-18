using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public interface ICommand
{
    bool CanExecute(Update update);
    Task Execute(ITelegramBotClient client, Update update, CancellationToken token);
}
