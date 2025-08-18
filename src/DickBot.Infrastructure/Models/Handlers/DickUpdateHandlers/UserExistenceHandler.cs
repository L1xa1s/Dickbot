using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class UserExistenceHandler : DickUpdateHandler
{
    private readonly IUserRepository _user;

    public UserExistenceHandler(IUserRepository user)
    {
        _user = user;
    }
    public override async Task<bool> HandleRequest(ITelegramBotClient client, Update update, Chat chatInformation, User userInformation, CancellationToken token, UpdateContext? context = null)
    {
        if (!await _user.ThisIdExist(userInformation.Id, chatInformation.Id, token))
        {
            await _user.Create(new UserEntity(userInformation.Id, chatInformation.Id), token);
        }
        
        if (NextHandler != null)
            return await NextHandler.HandleRequest(client, update,chatInformation,userInformation, token);

        return true;
    }
}
