using DealWise.Domain.Prices;

namespace DealWise.Application.Prices;

public sealed record HistoryView(DateOnly From, DateOnly To, DayPrice[] Days, DayPrice? Lowest, DayPrice? Highest,
    DayPrice? Current, decimal? PercentAboveLowest, string Advice, bool IsSample);
