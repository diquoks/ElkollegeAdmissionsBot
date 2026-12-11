using MaxMessage = Max.Bot.Types.Message;
using MaxLinkedMessage = Max.Bot.Types.LinkedMessage;
using TelegramMessage = Telegram.BotAPI.AvailableTypes.Message;

namespace ElkollegeAdmissionsBot.Models.Bot;

public record BotMessage : BotUpdate
{
    public required string Id { get; init; }

    public required string Text { get; init; }

    public required BotMessage? LinkedMessage { get; init; }

    public static BotMessage FromMax(MaxMessage message) => new()
    {
        Id = message.Mid!,
        MessengerType = BotMessengerType.Max,
        ChatId = message.Recipient.ChatId!.Value,
        From = BotUser.FromMax(message.Sender!),
        Text = message.Text!,
        LinkedMessage = message.Link is not null
            ? FromMaxLinkedMessage(message.Link)
            : null
    };

    private static BotMessage FromMaxLinkedMessage(MaxLinkedMessage linkedMessage) => new()
    {
        Id = linkedMessage.Mid,
        MessengerType = BotMessengerType.Max,
        ChatId = linkedMessage.ChatId!.Value,
        From = BotUser.FromMax(linkedMessage.Sender!),
        Text = linkedMessage.Text!,
        LinkedMessage = null
    };

    public static BotMessage FromTelegram(TelegramMessage message) => new()
    {
        Id = message.MessageId.ToString(),
        MessengerType = BotMessengerType.Telegram,
        ChatId = message.Chat.Id,
        From = BotUser.FromTelegram(message.From!),
        Text = message.Text!,
        LinkedMessage = message.ReplyToMessage is not null
            ? FromTelegram(message.ReplyToMessage)
            : null
    };
}
