using DickBot.Core;
using DickBot.UseCases;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class CommandService(
    IUserRepository user,
    IDickService dickService,
    ILinkInlineKeyboardButton inlineKeyboard,
    ICommandErrorService commandErrorService) : ICommandService
{
    private readonly IUserRepository _user = user;
    private readonly IDickService _dickService = dickService;
    private readonly ILinkInlineKeyboardButton _inlineKeyboard = inlineKeyboard;
    private readonly ICommandErrorService _commandErrorService = commandErrorService;
    public async Task ProcessUpdatingDick(ITelegramBotClient client, Update update, CancellationToken token)
    {
        var chatInformation = update.Message!.Chat;
        var userInformation = update.Message!.From!;
        string link = $"[{userInformation.FirstName}](tg://user?id={userInformation.Id})";
        if (!await _user.ThisIdExist(userInformation.Id, chatInformation.Id, token))
        {
            await _user.Create(new UserEntity(userInformation.Id, chatInformation.Id), token);
        }
        var ban = await _user.GetBan(userInformation.Id, chatInformation.Id, token);
        if (DateTime.UtcNow >= ban)
        {
            var randomSize = await UpdateDick(userInformation.Id, chatInformation.Id, token);
            var dickSize = await _user.GetDickSize(userInformation.Id, chatInformation.Id, token);
            await SendUpdateMessage(client, update, link, chatInformation.Id, dickSize, randomSize, token);
        }
        else
        {
            var dickSize = await _user.GetDickSize(userInformation.Id, chatInformation.Id, token);
            await _commandErrorService.NextAttemptTomorrow(client, update, link, dickSize, token);
        }
    }
    private async Task<int> UpdateDick(long userId, long chatId, CancellationToken token)
    {
        var randomSize = _dickService.GenerateSize();

        await _user.UpdateSize(userId, chatId, randomSize, token);

        await _user.SetBan(userId, chatId, token);
        return randomSize;
    }
    private async Task SendUpdateMessage(ITelegramBotClient client, Update update, string link, long chatId, int dickSize, int randomSize, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: $"{link}, твой член {(randomSize < 0 ? "уменьшился" : "увеличился")} на {randomSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Теперь он равен {dickSize} {Sentence.MEASUREMENT_SYSTEM}\n" +
                  $"Ты занимаешь {await GetUserDickRank(token,chatId,dickSize)} место в группе!",
            cancellationToken: token,
            parseMode: ParseMode.Markdown);
    }
    public async Task SendStartMessage(ITelegramBotClient client, Update update, CancellationToken token)
    {
        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: TextCommands.START_COMMAND_TEXT,
            replyMarkup: update.Message.Chat.Type == ChatType.Private ? _inlineKeyboard.Get() : null,
            parseMode: ParseMode.Html,
            cancellationToken: token);
    }
    public async Task SendGroupTopMessage(ITelegramBotClient client, Update update, CancellationToken token)
    {
        var arrayTop = await _user.GetTopArray(token, chatId: update.Message!.Chat!.Id);
        await client.SendMessage(
            chatId: update.Message.Chat.Id,
            text: await CreateTop10List(client, arrayTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
    public async Task SendGlobalTopMessage(ITelegramBotClient client, Update update, CancellationToken token)
    {
        var globalTop = await _user.GetTopArray(token);

        await client.SendMessage(
            chatId: update.Message!.Chat.Id,
            text: await CreateTop10List(client, globalTop, token),
            parseMode: ParseMode.Markdown,
            cancellationToken: token);
    }
    private async Task<int> GetUserDickRank(CancellationToken token, long chatId, int dickSize)
    {
        var array = await _user.GetGroupMembers(chatId, token);
        return _dickService.GetMemberPosition(dickSize, array);
    }
    private async static Task<string> CreateTop10List(ITelegramBotClient client, UserEntity[] array, CancellationToken token)
    {
        var topList = new StringBuilder();
        for (int i = 0; i < (array.Length < 10 ? array.Length : 10); i++)
        {
            var chat = await client.GetChat(array[i].Id, token);
            topList.AppendLine($"{i + 1} | {chat.FirstName} — {array[i].DickSize} {Sentence.MEASUREMENT_SYSTEM}");
        }
        return topList.ToString();
    }
}