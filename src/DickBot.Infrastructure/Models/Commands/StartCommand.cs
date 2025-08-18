using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class StartCommand(ICommandService commandService) : ICommand
{
    private readonly ICommandService _commandService = commandService;
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith(CommandName.START_COMMAND)) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await _commandService.SendStartMessage(client,update,token);
    }
}