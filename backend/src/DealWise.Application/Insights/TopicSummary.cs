namespace DealWise.Application.Insights;

// Says only what the proven topics say. A sentence written by the AI could add a claim that no review made.
internal static class TopicSummary
{
    internal static string Write(IReadOnlyList<ReviewTopic> topics)
    {
        string[] parts =
        [
            .. Part("liked", Sentiment.Positive), .. Part("had mixed views on", Sentiment.Mixed),
            .. Part("disliked", Sentiment.Negative)
        ];
        return $"Some buyers {Join(parts)}.";

        IEnumerable<string> Part(string verb, Sentiment sentiment)
        {
            var names = topics.Where(t => t.Sentiment == sentiment).Select(t => InSentence(t.Name)).ToArray();
            return names.Length == 0 ? [] : [$"{verb} the {Join(names)}"];
        }
    }

    private static string Join(string[] parts) =>
        parts.Length == 1 ? parts[0] : $"{string.Join(", ", parts[..^1])} and {parts[^1]}";

    // "Battery life" becomes "battery life", while names such as "USB port" and "5G" keep their capitals.
    private static string InSentence(string name) =>
        name.Length > 1 && char.IsUpper(name[0]) && !name.Split(' ')[0].Skip(1).Any(char.IsUpper)
            ? char.ToLowerInvariant(name[0]) + name[1..] : name;
}
