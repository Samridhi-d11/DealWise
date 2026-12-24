namespace DealWise.Application.Insights;

// What one store page says. Reviews is null when the page shows none.
public sealed record PageInsight(ReviewSummary? Reviews, FoundOffer[] Offers);
