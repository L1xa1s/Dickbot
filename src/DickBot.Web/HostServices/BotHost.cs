using DickBot.Infrastructure;
using DickBot.UseCases;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace DickBot.Web;
public class BotHost
{
    private readonly TelegramBotClient _bot;
    private readonly string _nameBot;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly List<ICommand> _commands;
    private readonly UserRepository _user;
    private readonly DickService _dickService;
    public BotHost(string token, IServiceScopeFactory scopeFactory, string nameBot,UserRepository user, DickService dickService)
    {
        _nameBot = nameBot;
        _user = user;
        _dickService = dickService;
        _bot = new TelegramBotClient(token);
        _scopeFactory = scopeFactory;
        _commands = new List<ICommand>
        {
            new StartCommand(nameBot),
            new DickCommand(_user,_dickService),
        };
    }

    public void Start() => _bot.StartReceiving(UpdateHandler, ErrorHandler);

    private async Task UpdateHandler(ITelegramBotClient client, Update update, CancellationToken token)
    {
        using var scope = _scopeFactory.CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<UserRepository>();
        var dickService = scope.ServiceProvider.GetRequiredService<DickService>();

        var commands = new List<ICommand>
        {
            new StartCommand(_nameBot),
            new DickCommand(userRepository, dickService)
        };

        foreach (var command in commands.Where(c => c.CanExecute(update)))
        {
            await command.Execute(client, update, token);
        }
    }

    private static Task ErrorHandler(ITelegramBotClient client, Exception ex, CancellationToken token)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
        return Task.CompletedTask;
    }
}