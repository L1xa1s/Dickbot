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
            text: TextErrorCommands.ERROR_TEXT_COMMAND_AVAILABLE_PRIVATE_MESSAGES,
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
            text: $"{link}{Sentence.YOU_ALREADY_PLAYED}\n{Sentence.DICK_SIZE_NOW}{dickSize} {Sentence.MEASUREMENT_SYSTEM}.\n{Sentence.NEXT_ATTEMPT}",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
    public async Task Groups(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: TextErrorCommands.ERROR_TEXT_COMMAND_AVAILABLE_GROUPS,
            replyParameters: update.Message.MessageId,
            cancellationToken: token);
    }
}
