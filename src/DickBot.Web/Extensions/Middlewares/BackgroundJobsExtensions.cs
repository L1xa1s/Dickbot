using DickBot.Infrastructure;
using Hangfire;

namespace DickBot.Web;

public static class BackgroundJobsExtensions
{
    public static IApplicationBuilder ToggleUsersActive(this IApplicationBuilder app)
    {
        var recurringJobManager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();
        recurringJobManager.AddOrUpdate<ChatMembersChecker>(
            recurringJobId: "user-verification-weekly",
            methodCall: checker => checker.CheckAllActiveUsersAsync(CancellationToken.None),
            cronExpression: Cron.Weekly());
        return app;
    }
    public static IApplicationBuilder DeleteNonActiveUsers(this IApplicationBuilder app)
    {
        var recurringJobManager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();
        recurringJobManager.AddOrUpdate<DeleteNonActiveUsers>(
            recurringJobId: "non-active-user-delete",
            methodCall: delete => delete.DeleteNonActiveUsersAsync(CancellationToken.None),
            cronExpression: "0 0 1 1,7 *");
        return app;
    }
}
