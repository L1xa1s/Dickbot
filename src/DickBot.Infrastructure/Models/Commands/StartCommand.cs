using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class StartCommand(ILinkInlineKeyboardButton inlineKeyboard) : ICommand
{
    private readonly ILinkInlineKeyboardButton _inlineKeyboard = inlineKeyboard;
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/start")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: TextCommands.START_COMMAND_TEXT,
            replyMarkup: update.Message.Chat.Type == ChatType.Private ? _inlineKeyboard.Get() : null,
            parseMode: ParseMode.Html,
            cancellationToken: token);
    }
}