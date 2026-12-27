namespace DealWise.Application.Insights;

// What one store page says. Reviews is null when none could be read, which does not prove that there are none.
public sealed record PageInsight(ReviewSummary? Reviews, FoundOffer[] Offers);
