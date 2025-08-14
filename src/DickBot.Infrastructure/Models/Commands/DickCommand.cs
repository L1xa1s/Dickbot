using DickBot.UseCases;
using Telegram.Bot;
using Telegram.Bot.Types;
using DickBot.Core;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class DickCommand(
    IUserRepository user,
    IDickService dickService,
    ICommandErrorService errorService,
    ICommandService commandService) : ICommand
{
    private readonly IUserRepository _user = user;
    private readonly IDickService _dickService = dickService;
    private readonly ICommandErrorService _commandErrorService = errorService;
    private readonly ICommandService _commandService = commandService;

    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/dick")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if(update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }
        var chatInformation = update.Message.Chat;
        var userInformation = update.Message!.From!;
        string link = $"[{userInformation.FirstName}](tg://user?id={userInformation.Id})";
        if (!await _user.ThisIdExist(userInformation.Id, chatInformation.Id, token))
        {
            await _user.Create(new UserEntity(userInformation.Id, chatInformation.Id), token);
        }
        var ban = await _user.GetBan(userInformation.Id, chatInformation.Id ,token);
        if (DateTime.UtcNow >= ban)
        {
            var randomSize = await _commandService.UpdateDick(client,update,userInformation.Id,chatInformation.Id,token,_dickService,_user);
            var dickSize = await _user.GetDickSize(userInformation.Id, chatInformation.Id, token);
            await _commandService.SendUpdateMessage(client, update, link,chatInformation.Id, dickSize, randomSize, token, _dickService,_user);
        }
        else
        {
            var dickSize = await _user.GetDickSize(userInformation.Id, chatInformation.Id, token);
            await _commandErrorService.NextAttemptTomorrow(client, update, link, dickSize, token);
        }
    }
}
