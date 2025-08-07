using DickBot.Core;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class GlobalTopCommand(IUserRepository user) : ICommand
{
    private readonly IUserRepository _user = user;

    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/global_top")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if(update.Message!.Chat!.Type != ChatType.Private)
        {
            await client.SendMessage(
                chatId: update.Message.Chat.Id,
                text: Text.ERROR_TEXT_COMMAND_AVAILABLE_PRIVATE_MESSAGES,
                replyParameters: update.Message.MessageId,
                cancellationToken: token);
            return;
        }
        var globalTop = await _user.GetGlobalTop(token);

        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: await CreateTopList(client, globalTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
    private static async Task<string> CreateTopList(ITelegramBotClient client, UserEntity[] array, CancellationToken token)
    {
        var topList = new StringBuilder();
        for (int i = 0; i < array.Length; i++)
        {
            var chat = await client.GetChat(array[i].Id, token);
            topList.AppendLine($"{i + 1} | {chat.FirstName} — {array[i].DickSize} см");
        }
        return topList.ToString();
    }
}