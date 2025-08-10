using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GlobalTopCommand(
    IUserRepository user, 
    ICommandErrorService commandErrorService, 
    ICommandService commandService) : ICommand
{
    private readonly IUserRepository _user = user;
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    private readonly ICommandService _commandService = commandService;

    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/global_top")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if(update.Message!.Chat!.Type != ChatType.Private)
        {
            await _commandErrorService.PrivateMessages(client, update, token);
            return;
        }
        var globalTop = await _user.GetGlobalTop(token);

        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: await _commandService.CreateTop10List(client, globalTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
}