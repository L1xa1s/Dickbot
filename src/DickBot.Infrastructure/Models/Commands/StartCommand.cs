using DickBot.Core;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace DickBot.Infrastructure;

public class StartCommand : ICommand
{
    private readonly TelegramBotOptions _botSettings;
    public StartCommand(IOptions<TelegramBotOptions> botSettings)
    {
        _botSettings = botSettings.Value;
    }
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/start")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if (update.Message is null) return;
        var inviteLink = $"https://t.me/{_botSettings.Name}?startgroup=true";
        var inlineKeyboard = InlineKeyboardButton.WithUrl("Добавить бота в группу",inviteLink);

        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: Text.START_TEXT,
            replyMarkup: update.Message.Chat.Type == ChatType.Private ? inlineKeyboard : null,
            parseMode: ParseMode.Html,
            cancellationToken: token);
    }
}