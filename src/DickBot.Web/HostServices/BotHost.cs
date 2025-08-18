using Telegram.Bot;
using Telegram.Bot.Types;
using DickBot.Infrastructure;
using DickBot.Core;
using Microsoft.Extensions.Options;

namespace DickBot.Web;

public class BotHost
{
    private readonly TelegramBotClient _bot;
    private readonly IServiceScopeFactory _scopeFactory;

    public BotHost(IOptions<TelegramBotOptions> token, IServiceScopeFactory scopeFactory)
    {
        _bot = new TelegramBotClient(token.Value.Token);
        _scopeFactory = scopeFactory;
    }

    public async Task Start()
    {
        _bot.StartReceiving(UpdateHandler, ErrorHandler);
        await RegisterCommands();
    }
    private async Task RegisterCommands()
    {
        using var scope = _scopeFactory.CreateScope();
        var commands = scope.ServiceProvider.GetServices<CommandBase>();
        List<BotCommand> botCommands = new List<BotCommand>();
        foreach (var command in commands)
        {
            botCommands.Add(new BotCommand { Command = command.Name, Description = command.Description });
        }
        await _bot.SetMyCommands(botCommands);
    }
    private async Task UpdateHandler(ITelegramBotClient client, Update update, CancellationToken token)
    {
        using var scope = _scopeFactory.CreateScope();
        var commands = scope.ServiceProvider.GetServices<CommandBase>();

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