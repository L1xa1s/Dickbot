using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;

public class StartCommand(ICommandService commandService) : CommandBase
{
    private readonly ICommandService _commandService = commandService;

    public override string Name => CommandName.START_COMMAND;

    public override string Description => CommandDescription.START_DESCRIPTION;

    public override async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await _commandService.SendStartMessage(client,update,token);
    }
}