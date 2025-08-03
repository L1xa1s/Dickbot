namespace DickBot.Web;

public static class BotHostMiddleware
{
    public static IApplicationBuilder StartTelegramBot(this IApplicationBuilder app)
    {
        var botHost = app.ApplicationServices.GetRequiredService<BotHost>();
        botHost.Start();
        return app;
    }
}