using DickBot.Infrastructure;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using Telegram.Bot;

namespace DickBot.Web;

[Route("api/[controller]")]
[ApiController]
public class UserVerificationController : ControllerBase
{
    private readonly ChatMembersChecker _checker;
    private readonly ITelegramBotClient _botClient;

    public UserVerificationController(
        ChatMembersChecker checker,
        ITelegramBotClient botClient)
    {
        _checker = checker;
        _botClient = botClient;
    }

    [HttpPost]
    public async Task<IActionResult> Start(CancellationToken cancellationToken)
    {
        await _checker.CheckAllActiveUsersAsync(cancellationToken);
        //RecurringJob.AddOrUpdate(recurringJobId: "userVerification", methodCall: () => Console.WriteLine("test"),cronExpression: Cron.Weekly());
        return Ok();
    }
}
