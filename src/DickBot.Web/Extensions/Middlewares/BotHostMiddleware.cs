namespace DickBot.Web;

public static class BotHostMiddleware
{
    public static async Task<IApplicationBuilder> LaunchTelegramBotAsync(this IApplicationBuilder app)
    {
        var botHost = app.ApplicationServices.GetRequiredService<BotHost>();
        await botHost.Start();
        return app;
    }
}