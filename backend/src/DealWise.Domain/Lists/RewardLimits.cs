using DealWise.Domain.Benefits;
using DealWise.Domain.Savings;

namespace DealWise.Domain.Lists;

// A periodic reward limit belongs to the card, so split orders must share it.
internal static class RewardLimits
{
    internal static decimal Later(IEnumerable<SavingsPlan> plans, IReadOnlyDictionary<long, RewardProgram> programs)
    {
        var total = 0m;
        var shared = new Dictionary<(Guid, string), (decimal Sum, decimal Limit)>();
        foreach (var plan in plans)
        {
            var reward = plan.RewardValue?.Value ?? 0;
            total += plan.Later - reward;
            if (reward == 0) continue;
            if (plan.Reward is not { MaximumBenefit: { } cap, CapPeriod: not CapPeriod.Transaction } benefit)
            {
                total += reward;
                continue;
            }
            var limit = benefit.RewardProgramId is { } id ? cap * programs[id].InrPerPoint!.Value : cap;
            var key = (plan.Card!.Id, benefit.BenefitCode);
            shared[key] = (shared.GetValueOrDefault(key).Sum + reward, limit);
        }
        return total + shared.Values.Sum(s => Math.Min(s.Sum, s.Limit));
    }
}
