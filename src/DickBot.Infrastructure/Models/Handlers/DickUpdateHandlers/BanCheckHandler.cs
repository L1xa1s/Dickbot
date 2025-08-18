using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class BanCheckHandler : DickUpdateHandler
{
    private readonly IUserRepository _user;
    private readonly DickUpdateHandler _unbannedHandler;
    private readonly DickUpdateHandler _bannedHandler;
    public BanCheckHandler(IUserRepository user, DickUpdateHandler unbannedHandler, DickUpdateHandler bannedHandler)
    {
        _user = user;
        _unbannedHandler = unbannedHandler;
        _bannedHandler = bannedHandler;
    }
    public override async Task<bool> HandleRequest(ITelegramBotClient client, Update update, Chat chatInformation, User userInformation, CancellationToken token, UpdateContext? context = null)
    {
        var ban = await _user.GetBan(userInformation.Id, chatInformation.Id, token);
        if (DateTime.UtcNow >= ban)
        {
            return await (_unbannedHandler.HandleRequest(client, update, chatInformation, userInformation, token) ?? Task.FromResult(true));
        }
        else
        {
            return await (_bannedHandler.HandleRequest(client, update, chatInformation, userInformation, token) ?? Task.FromResult(true));
        }
    }
}
