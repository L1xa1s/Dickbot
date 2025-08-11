using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GroupTopCommand(
    ICommandErrorService commandErrorService) : ICommand
{
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/top_dick")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if (update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }

    }
}
