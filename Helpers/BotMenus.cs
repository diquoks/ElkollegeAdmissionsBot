using ElkollegeAdmissionsBot.Models.Bot;
using ElkollegeAdmissionsBot.Models.FAQ;

namespace ElkollegeAdmissionsBot.Helpers;

public static class BotMenus
{
    public static BotMenu Default(bool isFromCommand) => new(
        $"""
         <b>Извините, я не могу ответить на {(isFromCommand ? "эту команду" : "это сообщение")}.</b>

         Вы можете поискать ответ на свой вопрос в <b>главном меню</b>, или <b>написать сообщение</b> для приёмной комиссии.
         Воспользуйтесь кнопками ниже:
         """,
        new BotKeyboardBuilder()
            .Append(BotButtons.Start)
            .AppendRow()
            .Append(BotButtons.WriteCustomQuestion)
            .Build());

    public static BotMenu Start(string botName, IReadOnlyDictionary<string, FrequentlyAskedTopic> faqTopics)
    {
        var keyboardBuilder = new BotKeyboardBuilder();

        if (faqTopics.Count > 0)
        {
            foreach (var pair in faqTopics)
                keyboardBuilder
                    .AppendRow()
                    .Append(BotButtons.Topic(pair.Value.Title, pair.Key));

            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.EllipsisJustAnswer);
        }

        keyboardBuilder
            .AppendRow()
            .Append(BotButtons.AskCustomQuestion);

        return new BotMenu(
            $"""
             <b>Привет, я {botName}!</b>

             Здесь вы сможете найти ответы на часто задаваемые вопросы, а также задать свой вопрос приёмной комиссии.

             Выберите нужную тему из списка ниже:
             """,
            keyboardBuilder.Build());
    }

    public static BotMenu Status(IReadOnlyDictionary<BotMessengerType, int> usersCount) => new(
        $"""
         <b>Количество пользователей:</b>

         {string.Join('\n', Enum.GetValues<BotMessengerType>().Select(type => $"• {type}: {usersCount.GetValueOrDefault(type)}"))}
         """);

    public static BotMenu Topic(FrequentlyAskedTopic faqTopic, string faqTopicKey,
        IReadOnlyDictionary<string, FrequentlyAskedSection> faqSections)
    {
        var keyboardBuilder = new BotKeyboardBuilder();

        if (faqSections.Count > 0)
        {
            foreach (var pair in faqSections)
                keyboardBuilder
                    .AppendRow()
                    .Append(BotButtons.Section(pair.Value.Title, faqTopicKey, pair.Key));

            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.EllipsisJustAnswer);
        }

        keyboardBuilder
            .AppendRow()
            .Append(BotButtons.TopicCustomQuestion)
            .AppendRow()
            .Append(BotButtons.BackTo(CallbackStrings.StartCallback));

        return new BotMenu(
            $"""
             <b>Тема «{faqTopic.Title}»</b>

             О чём ваш вопрос?
             Выберите подходящий раздел из списка ниже:
             """,
            keyboardBuilder.Build());
    }

    public static BotMenu Section(FrequentlyAskedSection faqSection, string faqTopicKey, bool isCustomQuestion)
    {
        var keyboardBuilder = new BotKeyboardBuilder();

        if (faqSection.Links is not null && faqSection.Links.Length > 0)
        {
            foreach (var faqSectionLink in faqSection.Links)
                keyboardBuilder
                    .AppendRow()
                    .Append(BotButtons.SectionLink(faqSectionLink));

            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.EllipsisJustAnswer);
        }

        if (isCustomQuestion)
            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.BackTo(CallbackStrings.CheckCustomQuestionCallback));
        else
            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.SectionCustomQuestion)
                .AppendRow()
                .Append(BotButtons.BackTo(CallbackStrings.TopicCallback(faqTopicKey)));

        return new BotMenu(
            $"""
             <b>Раздел «{faqSection.Title}»</b>

             {faqSection.Text}
             """,
            keyboardBuilder.Build());
    }

    public static BotMenu AskCustomQuestion => new(
        "<b>Задайте свой вопрос приёмной комиссии:</b>",
        new BotKeyboardBuilder()
            .Append(BotButtons.CancelTo(CallbackStrings.StartCallback))
            .Build());

    public static BotMenu CheckCustomQuestion(IReadOnlyDictionary<string, FrequentlyAskedSection> faqSections,
        bool withSendButton)
    {
        var keyboardBuilder = new BotKeyboardBuilder();

        foreach (var pair in faqSections)
            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.CustomQuestionSection(pair.Value.Title, pair.Key));

        keyboardBuilder
            .AppendRow()
            .Append(BotButtons.EllipsisJustAnswer);

        if (withSendButton)
            keyboardBuilder
                .AppendRow()
                .Append(BotButtons.SendCustomQuestion);

        keyboardBuilder
            .AppendRow()
            .Append(BotButtons.FoundCustomQuestion);

        return new BotMenu(
            """
            <b>Возможно у меня уже есть ответ на ваш вопрос!</b>

            Попробуйте выбрать нужную тему из списка ниже:
            """,
            keyboardBuilder.Build());
    }

    public static BotMenu CustomQuestionAsked => new(
        """
        <b>Вопрос отправлен!</b>

        Ответное сообщение будет переслано в этот чат.
        """,
        new BotKeyboardBuilder()
            .Append(BotButtons.ExpandCustomQuestion)
            .Build());

    public static BotMenu FoundCustomQuestion => new(
        """
        <b>Рад что смог вам помочь!</b>

        Если у вас возникнут ещё вопросы — обращайтесь!
        """,
        new BotKeyboardBuilder()
            .Append(BotButtons.Start)
            .AppendRow()
            .Append(BotButtons.OneMoreCustomQuestion)
            .Build());

    public static BotMenu AnswerCannotBeSent => new(
        """
        <b>Ответ не может быть отправлен!</b>

        Исходное сообщение не найдено.
        """);

    public static BotMenu AnswerFromAdminGroup(string text, bool withCustomQuestionButton) => new(
        $"""
         <b>Ответ от приёмной комиссии:</b>

         «{text}»
         """,
        withCustomQuestionButton
            ? new BotKeyboardBuilder()
                .Append(BotButtons.ReplyAsCustomQuestion)
                .Build()
            : null);

    public static BotMenu ForwardToAdminGroup(BotMessage message) => new(
        $"""
         <b>Новое сообщение из {message.MessengerType}:</b>

         «{message.Text}»
         {ReadableSenderInfo(message.From)}
         """,
        new BotKeyboardBuilder()
            .Append(BotButtons.BlockUser(message.From.Id, message.MessengerType))
            .Build());

    public static BotMenu UserBlockedSuccessfully(long targetUserId, BotUser sender) => new(
        $"""
         <b>{ReadableUserId(targetUserId)} заблокирован!</b>

         {ReadableSenderInfo(sender)}
         """);

    public static BotMenu UserAlreadyBlocked(long targetUserId, BotUser sender) => new(
        $"""
         <b>{ReadableUserId(targetUserId)} уже заблокирован!</b>

         {ReadableSenderInfo(sender)}
         """);

    private static string ReadableSenderInfo(BotUser sender) =>
        $"Отправитель: {sender.FullName} ({ReadableUserId(sender.Id)})";

    private static string ReadableUserId(long userId) =>
        $"<pre>{userId}</pre>";
}
