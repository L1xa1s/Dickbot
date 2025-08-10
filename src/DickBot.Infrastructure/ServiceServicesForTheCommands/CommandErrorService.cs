using DickBot.Core;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class CommandErrorService : ICommandErrorService
{
    public async Task PrivateMessages(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: Text.ERROR_TEXT_COMMAND_AVAILABLE_PRIVATE_MESSAGES,
            replyParameters: update.Message.MessageId,
            cancellationToken: token);
    }
    public async Task NextAttemptTomorrow(
        ITelegramBotClient client,
        Update update,
        string link,
        int dickSize,
        CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: $"{link}{Text.YOU_ALREADY_PLAYED}\n{Text.DICK_SIZE_NOW}{dickSize} {Text.MEASUREMENT_SYSTEM}.\n{Text.NEXT_ATTEMPT}",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
}
