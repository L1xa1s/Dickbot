using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace DickBot.Infrastructure;

public class StartCommand : ICommand
{
    private readonly string _nameBot;
    public StartCommand(string nameBot)
    {
        _nameBot = nameBot;
    }
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/start")) ?? false;

    public Task Execute(ITelegramBotClient client, Update update, IServiceProvider serviceProvider, CancellationToken token)
    {
        var inviteLink = $"https://t.me/{_nameBot}?startgroup=true";
        var inlineKeyboard = InlineKeyboardButton.WithUrl("Добавить бота в группу",inviteLink);

        if(update.Message?.Chat.Type == ChatType.Private)
        {
            return client.SendMessage(
                chatId: update.Message.Chat.Id,
                text: Text.START_TEXT,
                replyMarkup: inlineKeyboard,
                parseMode: ParseMode.MarkdownV2,
                cancellationToken: token);
        }
        else if(update.Message?.Chat.Type == ChatType.Group)
        {
            return client.SendMessage(
                chatId: update.Message.Chat.Id,
                text: Text.START_TEXT,
                cancellationToken: token);
        }
        return Task.CompletedTask;
    }
}