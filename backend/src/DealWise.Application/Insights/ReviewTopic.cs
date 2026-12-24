namespace DealWise.Application.Insights;

// Mentions is null when the source gave no count. The quote is copied from the store page, never rewritten.
public sealed record ReviewTopic(string Name, Sentiment Sentiment, int? Mentions, string? Quote);
