using DickBot.Core;
using DickBot.Infrastructure;
using DickBot.UseCases;
using DickBot.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddControllers();
services.AddOpenApi();
services.AddDbContext<UserDbContext>(options =>
{
    options.UseNpgsql(configuration.GetConnectionString(nameof(UserDbContext)));
});

services.Configure<TelegramBotOptions>(configuration.GetSection(nameof(TelegramBotOptions)));

services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IDickService, DickService>();
services
    .AddScoped<UserExistenceHandler>()
    .AddScoped<UpdateDickHandler>()
    .AddScoped<SendUpdateMessageHandler>()
    .AddScoped<NextAttemptTomorrowMessageHandler>();

services.AddScoped<BanCheckHandler>(provider =>
{
    var userRepo = provider.GetRequiredService<IUserRepository>();

    // Сначала получаем оба обработчика
    var updateDickHandler = provider.GetRequiredService<UpdateDickHandler>();
    var sendUpdateHandler = provider.GetRequiredService<SendUpdateMessageHandler>();

    // Вручную связываем их в цепочку
    updateDickHandler.SetNext(sendUpdateHandler);

    var bannedHandler = provider.GetRequiredService<NextAttemptTomorrowMessageHandler>();

    return new BanCheckHandler(userRepo, updateDickHandler, bannedHandler);
});

services.AddScoped<ICommandService, CommandService>();
services.AddScoped<DickUpdateHandler>(provider =>
{
    return provider.GetRequiredService<UserExistenceHandler>()
        .SetNext(provider.GetRequiredService<BanCheckHandler>());
});

services.AddTransient<CommandBase, StartCommand>();
services.AddTransient<CommandBase, DickCommand>();
services.AddTransient<CommandBase, GlobalTopCommand>();
services.AddTransient<CommandBase, GroupTopCommand>();

services.AddSingleton<ICommandErrorService, CommandErrorService>();
services.AddSingleton<ILinkInlineKeyboardButton, LinkInlineKeyboardButton>();
services.AddSingleton<BotHost>(provider =>
{
    var options = provider.GetRequiredService<IOptions<TelegramBotOptions>>();
    var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();
    return new BotHost(options, scopeFactory);
});

var app = builder.Build();

app.UseDeveloperExceptionPage();

app.UseHttpsRedirection();
app.UseHsts();

app.UseRouting();
app.UseStaticFiles();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.StartTelegramBot();

await app.RunAsync();