namespace DealWise.Application.Insights;

public sealed record ProductInsights(bool IsSample, DateTime CheckedAt, StoreInsight[] Stores);
