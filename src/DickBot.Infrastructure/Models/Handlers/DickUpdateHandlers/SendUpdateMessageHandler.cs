using DickBot.Core;
using DickBot.UseCases;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class SendUpdateMessageHandler : DickUpdateHandler
{
    private readonly IDickService _dickService;
    private readonly IUserRepository _user;
    public SendUpdateMessageHandler(IDickService dickService, IUserRepository user)
    {
        _dickService = dickService;
        _user = user;
    }
    public override async Task<bool> HandleRequest(ITelegramBotClient client, Update update, Chat chatInformation, User userInformation, CancellationToken token, UpdateContext? context = null!)
    {
        var link = $"[{userInformation.FirstName}](tg://user?id={userInformation.Id})";
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: $"{link}, твой член {(context!.RandomSize < 0 ? "уменьшился" : "увеличился")} на {context.RandomSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Теперь он равен {context.DickSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Ты занимаешь {await GetUserDickRank(token, chatInformation.Id, context.DickSize)} место в группе!",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
        return true;
    }
    private async Task<int> GetUserDickRank(CancellationToken token, long chatId, int dickSize)
    {
        var array = await _user.GetGroupMembers(chatId, token);
        return _dickService.GetMemberPosition(dickSize, array);
    }
}
