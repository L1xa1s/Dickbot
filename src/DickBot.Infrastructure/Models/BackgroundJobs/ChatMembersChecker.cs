using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace DickBot.Infrastructure;

public class ChatMembersChecker
{
    private readonly IUserRepository _user;
    private readonly ITelegramBotClient _client;
    public ChatMembersChecker(IUserRepository user, ITelegramBotClient client)
    {
        _user = user;
        _client = client;
    }
    public async Task CheckAllActiveUsersAsync(CancellationToken cancellationToken)
    {
        var users = await _user.GetActiveUsers(cancellationToken);

        // Создаем блокирующую коллекцию для потокобезопасного доступа
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount, // Ограничиваем количество потоков
            CancellationToken = cancellationToken
        };

        await Parallel.ForEachAsync(users, parallelOptions, async (user, ct) =>
        {
            try
            {
                ChatMember chatMember = await _client.GetChatMember(
                    chatId: user.ChatId,
                    userId: user.Id);

                if (chatMember.Status is ChatMemberStatus.Left or ChatMemberStatus.Kicked)
                {
                    user.ToggleActive();
                    user.SetLeftTime();
                    await _user.SaveEditingUser(user, ct);
                }
            }
            catch (ApiRequestException ex) when (ex.ErrorCode == 400)
            {
                user.ToggleActive();
                user.SetLeftTime();
                await _user.SaveEditingUser(user, ct);
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Ошибка при обработке пользователя {user.Id}: {ex.Message}");
                user.ToggleActive();
                user.SetLeftTime();
                await _user.SaveEditingUser(user, ct);
            }
        });
    }
}
