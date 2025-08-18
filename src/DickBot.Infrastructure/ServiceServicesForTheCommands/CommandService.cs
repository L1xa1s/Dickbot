using DickBot.Core;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class CommandService(
    IUserRepository user,
    ILinkInlineKeyboardButton inlineKeyboard,
    DickUpdateHandler dickUpdateHandler) : ICommandService
{
    private readonly IUserRepository _user = user;
    private readonly ILinkInlineKeyboardButton _inlineKeyboard = inlineKeyboard;
    private readonly DickUpdateHandler _dickUpdateHandler = dickUpdateHandler;
    public async Task ProcessUpdatingDick(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await _dickUpdateHandler.HandleRequest(
            client,
            update,
            update.Message!.Chat,
            update.Message!.From!,
            token);
    }
    public async Task SendStartMessage(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: TextCommands.START_COMMAND_TEXT,
            replyMarkup: update.Message.Chat.Type == ChatType.Private ? _inlineKeyboard.Get() : null,
            parseMode: ParseMode.Html,
            cancellationToken: token);
    }
    public async Task SendGroupTopMessage(ITelegramBotClient client, Update update, CancellationToken token)
    {
        var arrayTop = await _user.GetTopArray(token, chatId: update.Message!.Chat!.Id);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: await CreateTop10List(client, arrayTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
    public async Task SendGlobalTopMessage(ITelegramBotClient client, Update update, CancellationToken token)
    {
        var globalTop = await _user.GetTopArray(token);

        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: await CreateTop10List(client, globalTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
    private async static Task<string> CreateTop10List(ITelegramBotClient client, UserEntity[] array, CancellationToken token)
    {
        var topList = new StringBuilder();
        for (int i = 0; i < (array.Length < 10 ? array.Length : 10); i++)
        {
            var chat = await client.GetChat(array[i].Id, token);
            topList.AppendLine($"{i + 1} | {chat.FirstName} — {array[i].DickSize} {Sentence.MEASUREMENT_SYSTEM}");
        }
        return topList.ToString();
    }
}