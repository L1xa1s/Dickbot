using DickBot.Web;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services.AddControllers();
services.AddOpenApi();
services.AddSingleton<BotHost>(provider =>
{
    var config = provider.GetRequiredService<IConfiguration>();
    var token = config["TelegramBot:Token"] ??
        string.Empty;
    var nameBot = config["TelegramBot:Name"] ??
        string.Empty;
    var scopeFactory = provider.GetRequiredService<IServiceScopeFactory>();

    return new BotHost(token, scopeFactory, nameBot);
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