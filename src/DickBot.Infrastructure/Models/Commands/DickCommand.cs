using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class DickCommand(
    ICommandErrorService errorService,
    ICommandService commandService) : CommandBase
{
    private readonly ICommandErrorService _commandErrorService = errorService;
    private readonly ICommandService _commandService = commandService;

    public override string Name => CommandName.DICK_COMMAND;

    public override string Description => CommandDescription.DICK_DESCRIPTION;

    public override async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if(update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }
        await _commandService.ProcessUpdatingDick(client, update, token);
    }
}