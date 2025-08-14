using DickBot.Core;
using DickBot.UseCases;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public interface ICommandService
{
    Task<string> CreateTop10List(ITelegramBotClient client, UserEntity[] array, CancellationToken token);
    Task<int> UpdateDick(ITelegramBotClient client, Update update, long userId, long chatId, CancellationToken token, IDickService _dickService, IUserRepository _user);
    Task SendUpdateMessage(ITelegramBotClient client, Update update, string link, long chatId, int dickSize, int randomSize, CancellationToken token, IDickService _dickService, IUserRepository _user);
}