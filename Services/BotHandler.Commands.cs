using ElkollegeAdmissionsBot.Extensions;
using ElkollegeAdmissionsBot.Helpers;
using ElkollegeAdmissionsBot.Models.Bot;

namespace ElkollegeAdmissionsBot.Services;

public partial class BotHandler
{
    public async Task OnCommandAsync(BotMessage message, string commandName,
        CancellationToken cancellationToken = default)
    {
        logger.LogBotInteraction(message);

        switch (commandName)
        {
            case BotCommands.StartCommand:
            {
                await HandleStartCommandAsync(message, cancellationToken);
                break;
            }
            case BotCommands.StatusCommand
                when interconnectionService.IsInAdminGroup(message):
            {
                await HandleStatusCommandAsync(message, cancellationToken);
                break;
            }
            default:
            {
                await HandleUnknownCommandAsync(message, cancellationToken);
                break;
            }
        }
    }

    public async Task HandleStartCommandAsync(BotUpdate update, CancellationToken cancellationToken = default)
    {
        var state = await databaseManager.GetStateAsync(
            userId: update.From.Id,
            messengerType: update.MessengerType,
            cancellationToken: cancellationToken);

        state.ResetType();

        await client.SendMessageAsync(
            chatId: update.ChatId,
            menu: BotMenus.Start(
                botName: _botUser.FullName,
                faqTopics: faqProvider.Faq.Topics),
            cancellationToken: cancellationToken);

        await databaseManager.UpsertStateAsync(
            state: state,
            cancellationToken: cancellationToken);
    }

    private async Task HandleStatusCommandAsync(BotMessage message, CancellationToken cancellationToken = default)
    {
        var usersCount = await databaseManager.GetStatesCountAsync(cancellationToken);

        await client.SendMessageAsync(
            chatId: message.ChatId,
            menu: BotMenus.Status(
                usersCount: usersCount),
            cancellationToken: cancellationToken);
    }

    private async Task HandleUnknownCommandAsync(BotMessage message, CancellationToken cancellationToken = default)
    {
        await client.SendReplyAsync(
            chatId: message.ChatId,
            messageId: message.Id,
            menu: BotMenus.Default(
                isFromCommand: true),
            cancellationToken: cancellationToken);
    }
}
