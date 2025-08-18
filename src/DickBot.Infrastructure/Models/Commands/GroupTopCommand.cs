using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GroupTopCommand(
    ICommandErrorService commandErrorService,
    ICommandService commandService) : ICommand
{
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    private readonly ICommandService _commandService = commandService;
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith(CommandName.GROUP_TOP_COMMAND)) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if (update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }
        await _commandService.SendGroupTopMessage(client, update, token);
    }
}
