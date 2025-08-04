using DickBot.Infrastructure;
using DickBot.UseCases;
using DickBot.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddControllers();
services.AddOpenApi();
services.AddDbContext<UserDbContext>(options =>
{
    options.UseNpgsql(configuration.GetConnectionString(nameof(UserDbContext)));
});
services.AddScoped<UserRepository>();
services.AddScoped<DickService>();
services.AddSingleton<BotHost>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var token = config["TelegramBot:Token"] ??
        string.Empty;
    var nameBot = config["TelegramBot:Name"] ??
        string.Empty;
    var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();
    using var scope = scopeFactory.CreateScope();
    var userRepository = scope.ServiceProvider.GetRequiredService<UserRepository>();
    var dickService = scope.ServiceProvider.GetRequiredService<DickService>();
    return new BotHost(token, scopeFactory, nameBot, userRepository, dickService);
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