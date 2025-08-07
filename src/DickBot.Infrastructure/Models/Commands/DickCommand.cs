using DickBot.UseCases;
using Telegram.Bot;
using Telegram.Bot.Types;
using DickBot.Core;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class DickCommand : ICommand
{
    private readonly IUserRepository _user;
    private readonly IDickService _dickService;
    public DickCommand(IUserRepository user, IDickService dickService)
    {
        _user = user;
        _dickService = dickService;
    }
    public bool CanExecute(Update update) =>
        (update.Message?.Text?.StartsWith("/dick")) ?? false;

    public async Task Execute(ITelegramBotClient client, Update update, CancellationToken token)
    {
        var user = update.Message!.From!;
        string link = $"[{user.FirstName}](tg://user?id={user.Id})";
        if (!await _user.ThisIdExist(user.Id, token))
        {
            await _user.Create(new UserEntity(user.Id), token);
        }
        var ban = await _user.GetBan(user.Id, token);
        await (DateTime.UtcNow >= ban || ban is null
            ? UpdateDick(client, update, token, user.Id, link)
            : SendErrorMessage(client, update, token, user.Id, link));
    }
    private async Task UpdateDick(ITelegramBotClient client, Update update, CancellationToken token, long userId, string link)
    {
        var randomSize = _dickService.GenerateSize();

        await _user.UpdateSize(userId, randomSize, token);

        var dickSize = await _user.GetDickSize(userId, token);
        await _user.SetBan(userId,token);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: $"{link}, твой член {(randomSize < 0 ? "уменьшился" : "увеличился")} на {randomSize} см\n" +
                  $"Теперь он равен {dickSize} см",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
    private async Task SendErrorMessage(ITelegramBotClient client, Update update, CancellationToken token, long userId, string link)
    {
        var dickSize = await _user.GetDickSize(userId, token);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: $"{link}, ты уже играл.\nСейчас твой писюн равен {dickSize}.\nСледующая попытка будет доступна завтра.",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
}
