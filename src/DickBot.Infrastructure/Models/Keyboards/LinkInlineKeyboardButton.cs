using DickBot.Core;
using Microsoft.Extensions.Options;
using Telegram.Bot.Types.ReplyMarkups;

namespace DickBot.Infrastructure;

public class LinkInlineKeyboardButton(IOptions<TelegramBotOptions> botOptions) : ILinkInlineKeyboardButton
{
    private readonly TelegramBotOptions _botOptions = botOptions.Value;
    public InlineKeyboardButton Get()
    {
        var inviteLink = $"https://t.me/{_botOptions.Name}?startgroup=true";
        return InlineKeyboardButton.WithUrl(Sentence.ADD_BOT, inviteLink);
    }
}