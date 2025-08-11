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

services.AddTransient<ICommand, StartCommand>();
services.AddTransient<ICommand, DickCommand>();
services.AddTransient<ICommand, GlobalTopCommand>();
services.AddTransient<ICommand, GroupTopCommand>();

services.AddSingleton<ICommandErrorService, CommandErrorService>();
services.AddSingleton<ILinkInlineKeyboardButton, LinkInlineKeyboardButton>();
services.AddSingleton<ICommandService, CommandService>();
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

app.StartTelegramBot();

await app.RunAsync();