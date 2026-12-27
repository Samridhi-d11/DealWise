namespace DealWise.Application.Insights;

// One buyer's own words from the store page, possibly shortened. The reviewer's name is never kept.
public sealed record BuyerReview(int? Stars, string Text);
