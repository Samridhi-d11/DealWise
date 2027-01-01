namespace DealWise.Application.Insights;

// WrittenByAi tells the shopper that the summary rests on topics DealWise's AI found, not on the store's own words.
public sealed record ReviewSummary(string? Summary, bool WrittenByAi, ReviewTopic[] Topics,
    BuyerReview[] BuyerReviews);
