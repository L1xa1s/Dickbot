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
        var userInformation = update.Message!.From!;
        string link = $"[{userInformation.FirstName}](tg://user?id={userInformation.Id})";
        if (!await _user.ThisIdExist(userInformation.Id, token))
        {
            await _user.Create(new UserEntity(userInformation.Id), token);
        }
        var ban = await _user.GetBan(userInformation.Id, token);
        if (DateTime.UtcNow >= ban || ban is null)
        {
            var randomSize = await _commandService.UpdateDick(client,update,userInformation.Id,_user,_dickService,token);
            var dickSize = await _user.GetDickSize(userInformation.Id, token);
            await _commandService.SendUpdateMessage(client, update, link, dickSize, randomSize, token);
        }
        else
        {
            var dickSize = await _user.GetDickSize(userInformation.Id, token);
            await _commandErrorService.NextAttemptTomorrow(client, update, link, dickSize, token);
        }
    }
}
