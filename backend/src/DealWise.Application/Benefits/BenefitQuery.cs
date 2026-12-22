using System.ComponentModel.DataAnnotations;

namespace DealWise.Application.Benefits;

public sealed record BenefitQuery(
    [Required, MaxLength(64)] string Merchant,
    [Range(typeof(decimal), "1", "10000000", ParseLimitsInInvariantCulture = true)] decimal Amount);
