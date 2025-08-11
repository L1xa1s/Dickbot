using DickBot.Core;
using DickBot.UseCases;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class CommandService : ICommandService
{
    public async Task<string> CreateTop10List(ITelegramBotClient client, UserEntity[] array, CancellationToken token)
    {
        var topList = new StringBuilder();
        for (int i = 0; i < (array.Length < 10 ? array.Length : 10); i++)
        {
            var chat = await client.GetChat(array[i].Id, token);
            topList.AppendLine($"{i + 1} | {chat.FirstName} — {array[i].DickSize} {Sentence.MEASUREMENT_SYSTEM}");
        }
        return topList.ToString();
    }

    public async Task<int> UpdateDick(ITelegramBotClient client, Update update, long userId, IUserRepository user, IDickService dickService, CancellationToken token)
    {
        var randomSize = dickService.GenerateSize();

        await user.UpdateSize(userId, randomSize, token);

        await user.SetBan(userId, token);
        return randomSize;
    }
    public async Task SendUpdateMessage(ITelegramBotClient client, Update update, string link, int dickSize, int randomSize, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: $"{link}, твой член {(randomSize < 0 ? "уменьшился" : "увеличился")} на {randomSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Теперь он равен {dickSize} {Sentence.MEASUREMENT_SYSTEM}",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
}