using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Infrastructure;
public record class UpdateContext(int DickSize, int RandomSize);
public abstract class DickUpdateHandler
{
    protected DickUpdateHandler? NextHandler { get; private set; }

    public DickUpdateHandler SetNext(DickUpdateHandler nextHandler)
    {
        NextHandler = nextHandler;
        return NextHandler;
    }

    public abstract Task<bool> HandleRequest(ITelegramBotClient client, Update update,Chat chatInformation,User userInformation, CancellationToken token, UpdateContext? context = null);
}