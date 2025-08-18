using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GroupTopCommand(
    ICommandErrorService commandErrorService,
    ICommandService commandService) : CommandBase
{
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    private readonly ICommandService _commandService = commandService;

    public override string Name => CommandName.GROUP_TOP_COMMAND;

    public override string Description => CommandDescription.GROUP_TOP_DESCRIPTION;

    public override async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if (update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }
        await _commandService.SendGroupTopMessage(client, update, token);
    }
}
