using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class DickCommand(
    ICommandErrorService errorService,
    ICommandService commandService) : ICommand
{
    private readonly ICommandErrorService _commandErrorService = errorService;
    private readonly ICommandService _commandService = commandService;

    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith(CommandName.DICK_COMMAND)) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if(update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }
        await _commandService.ProcessUpdatingDick(client, update, token);
    }
}