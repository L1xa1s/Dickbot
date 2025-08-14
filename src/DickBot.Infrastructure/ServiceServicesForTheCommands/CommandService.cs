using DickBot.Core;
using DickBot.UseCases;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class CommandService : ICommandService
{
    //private readonly IUserRepository _user = user;
    //private readonly IDickService _dickService = dickService;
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
    private async Task<int> GetUserDickRank(CancellationToken token, long chatId, int dickSize, IDickService _dickService, IUserRepository _user)
    {
        var array = await _user.GetGroupMembers(chatId, token);
        return _dickService.GetMemberPosition(dickSize, array);
    }

    public async Task<int> UpdateDick(ITelegramBotClient client, Update update, long userId, long chatId, CancellationToken token, IDickService _dickService, IUserRepository _user)
    {
        var randomSize = _dickService.GenerateSize();

        await _user.UpdateSize(userId, chatId, randomSize, token);

        await _user.SetBan(userId, chatId, token);
        return randomSize;
    }
    public async Task SendUpdateMessage(ITelegramBotClient client, Update update, string link, long chatId, int dickSize, int randomSize, CancellationToken token, IDickService _dickService, IUserRepository _user)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: $"{link}, твой член {(randomSize < 0 ? "уменьшился" : "увеличился")} на {randomSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Теперь он равен {dickSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Ты занимаешь {await GetUserDickRank(token,chatId,dickSize, _dickService,_user)} место в группе!",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
}