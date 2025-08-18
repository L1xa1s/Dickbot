using DickBot.UseCases;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class UpdateDickHandler : DickUpdateHandler
{
    private readonly IUserRepository _user;
    private readonly IDickService _dickService;
    public UpdateDickHandler(IUserRepository user, IDickService dickService)
    {
        _dickService = dickService;
        _user = user;
    }
    public override async Task<bool> HandleRequest(ITelegramBotClient client, Update update, Chat chatInformation, User userInformation, CancellationToken token, UpdateContext? context = null)
    {
        var randomSize = await UpdateDick(userInformation.Id, chatInformation.Id, token);
        var dickSize = await _user.GetDickSize(userInformation.Id, chatInformation.Id, token);
        
        if (NextHandler != null)
            return await NextHandler.HandleRequest(client, update, chatInformation, userInformation, token,new UpdateContext(dickSize,randomSize));
        return true;
    }

    private async Task<int> UpdateDick(long userId, long chatId, CancellationToken token)
    {
        var randomSize = _dickService.GenerateSize();

        await _user.UpdateSize(userId, chatId, randomSize, token);

        await _user.SetBan(userId, chatId, token);
        return randomSize;
    }
}
