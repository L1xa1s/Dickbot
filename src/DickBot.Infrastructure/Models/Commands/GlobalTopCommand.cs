using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GlobalTopCommand(
    ICommandErrorService commandErrorService, 
    ICommandService commandService) : CommandBase
{
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    private readonly ICommandService _commandService = commandService;

    public override string Name => CommandName.GLOBAL_TOP_COMMAND;

    public override string Description => CommandDescription.GLOBAL_TOP_DESCRIPTION;

    public override async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if(update.Message!.Chat!.Type != ChatType.Private)
        {
            await _commandErrorService.PrivateMessages(client, update, token);
            return;
        }
        await _commandService.SendGlobalTopMessage(client, update, token);
    }
}