using ElkollegeAdmissionsBot.Extensions;
using ElkollegeAdmissionsBot.Helpers;
using ElkollegeAdmissionsBot.Models.Bot;
using ElkollegeAdmissionsBot.Models.Database;

namespace ElkollegeAdmissionsBot.Services;

public partial class BotHandler
{
    public async Task OnMessageAsync(BotMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogBotInteraction(message);

        var state = await databaseManager.GetStateAsync(
            userId: message.From.Id,
            messengerType: message.MessengerType,
            cancellationToken: cancellationToken);

        switch (state.Type)
        {
            case StateType.CustomQuestion:
            {
                await HandleCustomQuestionMessageAsync(message, state, cancellationToken);
                break;
            }
            default:
            {
                await HandleUnexpectedMessageAsync(message, cancellationToken);
                break;
            }
        }
    }

    private async Task HandleCustomQuestionMessageAsync(BotMessage message, DatabaseState state,
        CancellationToken cancellationToken = default)
    {
        state.ResetType();

        var faqSections = faqProvider.FindMatchingSections(message.Text);

        if (faqSections.Count > 0)
        {
            await client.SendReplyAsync(
                chatId: message.ChatId,
                messageId: message.Id,
                menu: BotMenus.CheckCustomQuestion(
                    faqSections: faqSections,
                    withSendButton: !(interconnectionService.IsInAdminGroup(message) || state.IsBlocked)),
                cancellationToken: cancellationToken);
        }
        else if (!state.IsBlocked)
        {
            await interconnectionService.ForwardToAdminGroupAsync(
                originalMessage: message,
                cancellationToken: cancellationToken);

            await client.SendReplyAsync(
                chatId: message.ChatId,
                messageId: message.Id,
                menu: BotMenus.CustomQuestionAsked,
                cancellationToken: cancellationToken);
        }

        await databaseManager.UpsertStateAsync(
            state: state,
            cancellationToken: cancellationToken);
    }

    private async Task HandleUnexpectedMessageAsync(BotMessage message,
        CancellationToken cancellationToken = default)
    {
        if (!interconnectionService.IsInAdminGroup(message) || message.LinkedMessage?.Id is null)
        {
            await client.SendReplyAsync(
                chatId: message.ChatId,
                messageId: message.Id,
                menu: BotMenus.Default(
                    isFromCommand: false),
                cancellationToken: cancellationToken);
            return;
        }

        var databaseMessage = await databaseManager.GetMessageAsync(
            id: message.LinkedMessage.Id,
            cancellationToken: cancellationToken);

        if (databaseMessage is null)
        {
            await client.SendReplyAsync(
                chatId: message.ChatId,
                messageId: message.Id,
                menu: BotMenus.AnswerCannotBeSent,
                cancellationToken: cancellationToken);
            return;
        }

        var targetState = await databaseManager.GetStateAsync(
            userId: databaseMessage.OriginalFromId,
            messengerType: databaseMessage.OriginalMessengerType,
            cancellationToken: cancellationToken);

        await interconnectionService.SendAnswerFromAdminGroupAsync(
            databaseMessage: databaseMessage,
            menu: BotMenus.AnswerFromAdminGroup(
                text: message.Text,
                withCustomQuestionButton: !targetState.IsBlocked),
            cancellationToken: cancellationToken);
    }
}
