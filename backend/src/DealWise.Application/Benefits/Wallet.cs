using DealWise.Domain.Benefits;

namespace DealWise.Application.Benefits;

public sealed record WalletPlan(long Id, long MerchantId, string Name);

public sealed record Wallet(WalletCard[] Cards, IReadOnlySet<long> ActivePlans,
    IReadOnlyDictionary<long, RewardProgram> Programs, IReadOnlyDictionary<long, WalletPlan> Plans);
