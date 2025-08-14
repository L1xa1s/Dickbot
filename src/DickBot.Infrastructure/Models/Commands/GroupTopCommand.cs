using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GroupTopCommand(
    IUserRepository user,
    ICommandErrorService commandErrorService,
    ICommandService commandService) : ICommand
{
    private readonly IUserRepository _user = user;
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    private readonly ICommandService _commandService = commandService;
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/top_dick")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if (update.Message!.Chat!.Type != ChatType.Group)
        {
            await _commandErrorService.Groups(client, update, token);
            return;
        }
        var globalTop = await _user.GetTopArray(token, chatId: update.Message!.Chat!.Id);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: await _commandService.CreateTop10List(client, globalTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
}
