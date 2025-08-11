using Telegram.Bot.Types.ReplyMarkups;

namespace DickBot.Infrastructure
{
    public interface ILinkInlineKeyboardButton
    {
        InlineKeyboardButton Get();
    }
}