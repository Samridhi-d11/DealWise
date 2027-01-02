namespace DealWise.Domain.Benefits;

public sealed record Purchase(long? MerchantId, decimal Amount, SpendChannel Channel, DateTime Instant,
    IReadOnlySet<long> ActivePlans);
