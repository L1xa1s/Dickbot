using DickBot.Core;
using DickBot.Infrastructure;
using DickBot.UseCases;
using DickBot.Web;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddHangfire(h => h.UsePostgreSqlStorage(p => p.UseNpgsqlConnection(configuration.GetConnectionString(nameof(PostgreSqlBootstrapperOptions)))));
services.AddHangfireServer();
services.AddControllers();
services.AddOpenApi();
services.AddDbContext<UserDbContext>(options =>
{
    options.UseNpgsql(configuration.GetConnectionString(nameof(UserDbContext)));
});

services.Configure<TelegramBotOptions>(configuration.GetSection(nameof(TelegramBotOptions)));

services.AddScoped<IUserRepository, UserRepository>();
services.AddScoped<IDickService, DickService>();
services.AddScoped<UserExistenceHandler>(provider =>
{
    var userRepo = provider.GetRequiredService<IUserRepository>();
    var banCheck = provider.GetRequiredService<BanCheckHandler>();
    var userExistence = new UserExistenceHandler(userRepo);
    userExistence.SetNext(banCheck);
    return userExistence;
});
services
    .AddScoped<UpdateDickHandler>()
    .AddScoped<SendUpdateMessageHandler>()
    .AddScoped<NextAttemptTomorrowMessageHandler>();

services.AddScoped<BanCheckHandler>(provider =>
{
    var userRepo = provider.GetRequiredService<IUserRepository>();

    var updateDickHandler = provider.GetRequiredService<UpdateDickHandler>();
    var sendUpdateHandler = provider.GetRequiredService<SendUpdateMessageHandler>();

    updateDickHandler.SetNext(sendUpdateHandler);

    var bannedHandler = provider.GetRequiredService<NextAttemptTomorrowMessageHandler>();

    return new BanCheckHandler(userRepo, updateDickHandler, bannedHandler);
});
services.AddScoped<ChatMembersChecker>();
services.AddScoped<ICommandService, CommandService>();
services.AddScoped<DickUpdateHandler>(provider =>
{
    return provider.GetRequiredService<UserExistenceHandler>();
});
services.AddTransient<CommandBase, StartCommand>();
services.AddTransient<CommandBase, DickCommand>();
services.AddTransient<CommandBase, GlobalTopCommand>();
services.AddTransient<CommandBase, GroupTopCommand>();

services.AddSingleton<ITelegramBotClient>(serviceProvider =>
{
    var options = serviceProvider.GetRequiredService<IOptions<TelegramBotOptions>>().Value;
    return new TelegramBotClient(options.Token);
});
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

app.UseHangfireDashboard();
app.MapControllers();

await app.MigrateDatabaseAsync();
await app.LaunchTelegramBotAsync();
app.ToggleUsersActive();
app.DeleteNonActiveUsers();

await app.RunAsync();