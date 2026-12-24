namespace DealWise.Application.Insights;

// What the AI says a page contains. Nothing here is trusted until PageEvidence finds it in the page.
public sealed record PageClaims(string? Summary, ClaimedTopic?[]? Topics, ClaimedOffer?[]? Offers);

public sealed record ClaimedTopic(string? Name, string? Sentiment, string? Quote);

public sealed record ClaimedOffer(string? Kind, string? Title, string? Code, decimal? Saving, decimal? MinimumOrder,
    string? Quote);
