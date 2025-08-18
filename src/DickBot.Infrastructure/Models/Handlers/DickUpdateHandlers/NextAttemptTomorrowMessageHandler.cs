using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class NextAttemptTomorrowMessageHandler : DickUpdateHandler
{
    private readonly IUserRepository _user;
    private readonly ICommandErrorService _commandErrorService;
    public NextAttemptTomorrowMessageHandler(IUserRepository user, ICommandErrorService commandErrorService)
    {
        _user = user;
        _commandErrorService = commandErrorService;
    }
    public override async Task<bool> HandleRequest(ITelegramBotClient client, Update update, Chat chatInformation, User userInformation, CancellationToken token, UpdateContext? context = null)
    {
        var link = $"[{userInformation.FirstName}](tg://user?id={userInformation.Id})";
        var dickSize = await _user.GetDickSize(userInformation.Id, chatInformation.Id, token);
        await _commandErrorService.NextAttemptTomorrow(client, update, link, dickSize, token);
        return true;
    }
}