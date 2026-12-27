namespace DealWise.Application.Insights;

// WrittenByAi tells the shopper that DealWise's AI wrote the summary, not the store.
public sealed record ReviewSummary(string? Summary, bool WrittenByAi, ReviewTopic[] Topics,
    BuyerReview[] BuyerReviews);
