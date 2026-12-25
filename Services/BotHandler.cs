using ElkollegeAdmissionsBot.Helpers;
using ElkollegeAdmissionsBot.Models.Bot;

namespace ElkollegeAdmissionsBot.Services;

public partial class BotHandler(
    ILogger logger,
    FaqProvider faqProvider,
    DatabaseManager databaseManager,
    IBotClient client,
    InterconnectionService interconnectionService)
{
    private BotUser _botUser = null!;

    public async Task<BotUser> PrepareAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _botUser = await client.GetMeAsync(cancellationToken);

            await client.SetMyCommandsAsync(
                commands: BotCommands.AllCommands,
                cancellationToken: cancellationToken);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Handler runs on @{BotUsername}.", _botUser.Username);

            return _botUser;
        }
        catch (Exception exp)
        {
            await OnExceptionAsync(exp, cancellationToken);

            throw new InvalidOperationException("Failed to run handler.");
        }
    }


    // ReSharper disable once AsyncMethodWithoutAwait
    public async Task OnExceptionAsync(Exception exp, CancellationToken cancellationToken = default)
    {
        switch (exp)
        {
            case OperationCanceledException:
            {
                cancellationToken.ThrowIfCancellationRequested();

                logger.LogWarning("Request timed out.\n{Type}: {Message}", exp.GetType().ToString(), exp.Message);

                break;
            }
            case HttpRequestException:
            {
                logger.LogError("An exception occurred.\n{Type}: {Message}", exp.GetType().ToString(), exp.Message);

                break;
            }
            default:
            {
                logger.LogError(exp, "An exception occurred.");

                break;
            }
        }
    }
}
