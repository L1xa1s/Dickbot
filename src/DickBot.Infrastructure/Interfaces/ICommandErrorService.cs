using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public interface ICommandErrorService
{
    Task NextAttemptTomorrow(ITelegramBotClient client, Update update, string link, int dickSize, CancellationToken token);
    Task PrivateMessages(ITelegramBotClient client, Update update, CancellationToken token);
}