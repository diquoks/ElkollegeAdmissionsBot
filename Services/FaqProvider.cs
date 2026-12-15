using System.Text.RegularExpressions;
using ElkollegeAdmissionsBot.Models.FAQ;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ElkollegeAdmissionsBot.Services;

public partial class FaqProvider
{
    public FrequentlyAskedQuestions Faq { get; }

    public FaqProvider()
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .Build();

        Faq = deserializer.Deserialize<FrequentlyAskedQuestions>(
            File.ReadAllText("Data/FrequentlyAskedQuestions.yaml"));
    }

    public IReadOnlyDictionary<string, FrequentlyAskedSection> FindMatchingSections(string input)
    {
        var inputWords = SplitIntoWords(input).ToHashSet(StringComparer.OrdinalIgnoreCase);

        return Faq.Sections
            .Where(pair => SplitIntoWords(string.Join(' ', pair.Value.Title, pair.Value.Text)).Any(inputWords.Contains))
            .ToDictionary();
    }

    [GeneratedRegex(@"\w+")]
    private static partial Regex WordsRegex { get; }

    private static IEnumerable<string> SplitIntoWords(string sentence) =>
        WordsRegex.Matches(sentence).Select(match => match.Value);
}
