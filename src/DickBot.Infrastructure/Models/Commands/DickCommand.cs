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
        if (update.Message?.Chat.Type == ChatType.Private ||
            update.Message?.From is null) return;

        var userId = update.Message.From.Id;
        if(!await _user.ThisIdExist(userId, token))
        {
            await _user.Create(new UserEntity(userId), token);
        }
        var ban = await _user.GetBan(userId, token);
        await (DateTime.UtcNow >= ban || ban is null
            ? UpdateDick(client, update, token, userId) 
            : SendErrorMessage(client, update, token, userId));
    }
    private async Task UpdateDick(ITelegramBotClient client, Update update, CancellationToken token, long userId)
    {
        var randomSize = _dickService.GenerateSize();

        await _user.UpdateSize(userId, randomSize, token);

        var dickSize = await _user.GetDickSize(userId, token);
        await _user.SetBan(userId,token);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: $"Твой член {(randomSize < 0 ? "уменьшился" : "увеличился")} на {randomSize} см\n" +
                  $"Теперь он равен {dickSize} см",
            cancellationToken: token);
    }
    private async Task SendErrorMessage(ITelegramBotClient client, Update update, CancellationToken token, long userId)
    {
        var dickSize = await _user.GetDickSize(userId, token);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: $"Ты уже играл.\nСейчас твой писюн равен {dickSize}.\nСледующая попытка будет доступна завтра.",
            cancellationToken: token);
    }
}
