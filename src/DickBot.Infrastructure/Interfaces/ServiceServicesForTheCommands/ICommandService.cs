using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public interface ICommandService
{
    Task ProcessUpdatingDick(ITelegramBotClient client, Update update, CancellationToken token);
    Task SendStartMessage(ITelegramBotClient client, Update update, CancellationToken token);
    Task SendGroupTopMessage(ITelegramBotClient client, Update update, CancellationToken token);
    Task SendGlobalTopMessage(ITelegramBotClient client, Update update, CancellationToken token);
}