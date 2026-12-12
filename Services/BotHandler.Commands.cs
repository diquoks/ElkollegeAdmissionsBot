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
        }
    }

    public async Task HandleStartCommandAsync(BotUpdate update, CancellationToken cancellationToken = default)
    {
        await client.SendMessageAsync(
            chatId: update.ChatId,
            menu: BotMenus.Start(
                botName: _botUser.FullName,
                faqTopics: faqProvider.Faq.Topics),
            cancellationToken: cancellationToken);
    }
}
