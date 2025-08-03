using DickBot.Infrastructure;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Web;
public class BotHost
{
    private readonly TelegramBotClient _bot;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly List<ICommand> _commands;
    public BotHost(string token, IServiceScopeFactory scopeFactory, string nameBot)
    {
        _bot = new TelegramBotClient(token);
        _scopeFactory = scopeFactory;
        _commands = new List<ICommand>
        {
            new StartCommand(nameBot),
        };
    }

    public void Start() => _bot.StartReceiving(UpdateHandler, ErrorHandler);

    private async Task UpdateHandler(ITelegramBotClient client, Update update, CancellationToken token)
    {
        using var scope = _scopeFactory.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        foreach (var command in from command in _commands
                                where command.CanExecute(update)
                                select command)
        {
            await command.Execute(client, update, serviceProvider, token);
        }
    }

    private static Task ErrorHandler(ITelegramBotClient client, Exception ex, CancellationToken token)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
        return Task.CompletedTask;
    }
}